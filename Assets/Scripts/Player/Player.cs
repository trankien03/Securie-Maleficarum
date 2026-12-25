using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : Entity
{
    [Header("Attack details")]
    public Vector2[] attackMovement;
    public float counterAttackDuration = .2f;

    public bool isBusy { get; private set; }
    [Header("Move info")]
    public float moveSpeed = 12f;
    public float jumpForce;
    public float swordReturnImpact;
    private float defaultMoveSpeed;
    private float defaultJumpForce;

    [Header("Jump help")]
    [SerializeField] private float ledgeJumpTime = .1f; // a jump still works this long after walking off a ledge
    [SerializeField] private float earlyJumpTime = .12f; // a jump pressed this long before landing still happens
    private float lastGroundedTime = -10;
    private float lastJumpPressTime = -10;

    [Header("Dash info")]   
    public float dashSpeed;
    public float dashDuration;
    private float defaultDashSpeed;
    public float dashDirection { get; private set; }

    [Header("Slope slide info")]
    [SerializeField] private float slopeSlideSpeed = 9;
    [SerializeField] private float slopeSlideAcceleration = 16;
    [SerializeField] private float slopeSlideBraking = 30;
    private float slideSpeed;
    private int lastSlideFrame = -10;

    [Header("Crouch info")]
    [SerializeField] private float crouchHeight = 1.3f;
    private Vector2 standingSize;
    private Vector2 standingOffset;


    public SkillManager skill { get; private set; }
    public GameObject sword {  get ; private set; }
    public PlayerFX fx { get; private set; }


    #region States
    public PlayerStateMachine stateMachine { get; private set; }

    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerCrouchState crouchState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }    
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerDashState dashState { get; private set; }

    public PlayerPrimaryAttackState primaryAttackState { get; private set; }
    public PlayerCounterAttackState counterAttackState { get; private set; }

    public PlayerAimSwordState aimSwordState { get; private set; }
    public PlayerCatchSwordState catchSwordState { get; private set; }
    public PlayerBlackholeState blackholeState { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new PlayerStateMachine();

        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        crouchState = new PlayerCrouchState(this, stateMachine, "Crouch");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState  = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlideState = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJumpState = new PlayerWallJumpState(this, stateMachine, "Jump");

        primaryAttackState = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
        counterAttackState = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");

        aimSwordState = new PlayerAimSwordState(this, stateMachine, "AimSword");
        catchSwordState = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
        blackholeState = new PlayerBlackholeState(this, stateMachine, "Jump");

        deadState = new PlayerDeadState(this, stateMachine, "Die");
    }

    protected override void Start()
    {
        base.Start();

                fx = GetComponent<PlayerFX>();

        skill = SkillManager.instance;

        stateMachine.Initialize(idleState);

        defaultMoveSpeed = moveSpeed;
        defaultJumpForce = jumpForce;
        defaultDashSpeed = dashSpeed;

        standingSize = bodyCollider.size;
        standingOffset = bodyCollider.offset;
        SaveManager.instance.FindAndLoad();
       
    }


    protected override void Update()
    {

        if (Time.timeScale == 0)
            return;

        base.Update();

        if (GameInput.GetDown(GameAction.Jump))
            lastJumpPressTime = Time.time;

        stateMachine.currentState.Update();

        CheckForDashInput();


        if (GameInput.GetDown(GameAction.Crystal) && skill.crystal.crystalUnlocked)
            skill.crystal.CanUseSkill();

        if (GameInput.GetDown(GameAction.BurningAxe) && skill.burningAxe.burningAxeUnlocked && !stats.isDead)
            skill.burningAxe.CanUseSkill();

        if (GameInput.GetDown(GameAction.Flask))
            Inventory.instance.UseFlask();
    }

    #region Jump help
    public void RememberGround() => lastGroundedTime = Time.time;
    public bool HasJustLeftGround() => Time.time - lastGroundedTime <= ledgeJumpTime;
    public bool WantsToJump() => Time.time - lastJumpPressTime <= earlyJumpTime;

    // One key press is one jump, and jumping or dropping down is not walking off a ledge
    public void UseUpJump()
    {
        lastJumpPressTime = -10;
        lastGroundedTime = -10;
    }
    #endregion

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        jumpForce = jumpForce * (1 - _slowPercentage);
        dashSpeed = dashSpeed * (1 - _slowPercentage);
        animator.speed = animator.speed * (1 - _slowPercentage);

        Invoke("ReturnDefaultSpeed", _slowDuration);
        
    }

    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    // Also true just above the ground, so walking over the top of a slope is not a fall
    // Standing still on a slope slides the player down, the steeper the faster. False when there is nothing to slide on
    public bool SlideDownSlope()
    {
        if (Time.frameCount > lastSlideFrame + 2)
            slideSpeed = 0;

        float slope = GetSlopeAngle(.1f);
        float wantedSpeed = -Mathf.Sin(slope * Mathf.Deg2Rad) * slopeSlideSpeed;

        slideSpeed = Mathf.MoveTowards(slideSpeed, wantedSpeed, (slope == 0 ? slopeSlideBraking : slopeSlideAcceleration) * Time.deltaTime);

        if (slideSpeed == 0)
        {
            if (Time.frameCount <= lastSlideFrame + 2)
                SetZeroVelocity();

            return false;
        }

        lastSlideFrame = Time.frameCount;

        if (!isKnockedBack)
            MoveAlongGround(slideSpeed);

        return true;
    }

    protected override bool CanRestOnSlope() => lastSlideFrame != Time.frameCount;

    public bool IsOnGround() => IsGroundDetected() || FindGroundBelow(.3f, out _);

    #region Crouching
    public void SetCrouchCollider(bool _crouched)
    {
        if (!_crouched)
        {
            bodyCollider.size = standingSize;
            bodyCollider.offset = standingOffset;
            return;
        }

        // The feet stay where they are
        float loweredBy = (standingSize.y - crouchHeight) / 2;
        bodyCollider.size = new Vector2(standingSize.x, crouchHeight);
        bodyCollider.offset = new Vector2(standingOffset.x, standingOffset.y - loweredBy);
    }

    public bool CanStandUp()
    {
        float missingHeight = standingSize.y - crouchHeight;
        RaycastHit2D ceiling = Physics2D.BoxCast(bodyCollider.bounds.center, new Vector2(standingSize.x * .8f, crouchHeight * .5f), 0, Vector2.up, crouchHeight * .25f + missingHeight, groundLayer);

        return !ceiling || ceiling.collider.usedByEffector;
    }

    public bool TryDropThroughPlatform()
    {
        if (!FindGroundBelow(.1f, out RaycastHit2D ground) || !ground.collider.usedByEffector)
            return false;

        StartCoroutine(DropThrough(ground.collider));
        return true;
    }

    private IEnumerator DropThrough(Collider2D _platform)
    {
        platformToIgnore = _platform;
        Physics2D.IgnoreCollision(bodyCollider, _platform, true);

        yield return new WaitForSeconds(.25f);

        while (_platform != null && bodyCollider.bounds.Intersects(_platform.bounds))
            yield return null;

        if (_platform != null)
            Physics2D.IgnoreCollision(bodyCollider, _platform, false);

        platformToIgnore = null;
    }
    #endregion

    public void AssignNewSword(GameObject _newSword)
    {
        sword = _newSword;
    }

    public void CatchTheSword()
    {
        stateMachine.ChangeState(catchSwordState);
        Destroy(sword);
    }

    public IEnumerator BusyFor(float _seconds)
    {
        isBusy = true;        

        yield return new WaitForSeconds(_seconds);
        isBusy = false;
    }

    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();

    private void CheckForDashInput()
    {
        if (IsWallDetected())
            return;

        if (skill.dash.dashUnlocked == false)
            return;


        if (GameInput.GetDown(GameAction.Dash) && SkillManager.instance.dash.CanUseSkill())
        {

            dashDirection = GameInput.Horizontal;

            if (dashDirection == 0)
                dashDirection = facingDirection;

            
            stateMachine.ChangeState(dashState);
        }
    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

    protected override void SetupZeroKnockbackPower()
    {
        knockbackPower = new Vector2(0, 0);
    }
}
