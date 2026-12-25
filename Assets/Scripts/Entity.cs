using System.Collections;
using UnityEngine;


public class Entity : MonoBehaviour
{

    #region Components
    public Animator animator { get; private set; }
    public Rigidbody2D rigidBody { get; private set; }
    
    public SpriteRenderer spriteRenderer { get; private set; }
    public CharacterStats stats { get; private set; }
    public CapsuleCollider2D bodyCollider {  get; private set; }
    #endregion

    [Header("Knockback info")]
    [SerializeField] protected Vector2 knockbackPower = new Vector2(7,12);
    [SerializeField] protected Vector2 knockbackOffset = new Vector2(.5f,2);
    [SerializeField] protected float knockbackDuration = .07f;
    protected bool isKnockedBack;

    [Header("Collision info")]
    public Transform attackCheck;
    public float attackCheckRadius = 1.2f;
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance = 1;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance = .8f;
    [SerializeField] protected LayerMask groundLayer;

    public int knockbackDirection { get; private set; }
    public int facingDirection { get; private set; } = 1;
    protected bool facingRight = true;

    public System.Action onFlipped;

    protected virtual void Awake()
    {

    }

    protected virtual void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        rigidBody = GetComponent<Rigidbody2D>();
        
        stats = GetComponent<CharacterStats>();
        bodyCollider = GetComponent<CapsuleCollider2D>();

        spritePosition = animator.transform.localPosition;
        attackCheckPosition = attackCheck.localPosition;
    }

    protected virtual void Update()
    {

    }

    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        
    }

    protected virtual void ReturnDefaultSpeed()
    {
        animator.speed = 1;
    }

    public virtual void DamageImpact() => StartCoroutine("HitKnockback");
 
    public virtual void SetupKnockbackDirection(Transform _damageSource)
    {
        if (_damageSource.position.x > transform.position.x)
            knockbackDirection = -1;
        else if (_damageSource.position.x < transform.position.x)
            knockbackDirection = 1;

       
    }

    public void SetupKnockbackPower(Vector2 _knockbackPower) => knockbackPower = _knockbackPower;
    protected virtual IEnumerator HitKnockback()
    {
        isKnockedBack = true;

        float xOffset = Random.Range(knockbackOffset.x, knockbackOffset.y);


        if(knockbackPower.x > 0 || knockbackPower.y > 0) // This line makes player immune to freeze effect when he takes hit
            rigidBody.velocity = new Vector2((knockbackPower.x + xOffset) * knockbackDirection, knockbackPower.y);

        yield return new WaitForSeconds(knockbackDuration);
        isKnockedBack = false;
        SetupZeroKnockbackPower();
    }

    protected virtual void SetupZeroKnockbackPower()
    {

    }

    #region Velocity
    public void SetZeroVelocity()
    {
        if (isKnockedBack)
            return;

        rigidBody.velocity = new Vector2(0, 0);
    }

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if (isKnockedBack)
            return;

        rigidBody.velocity = new Vector2(_xVelocity, _yVelocity);
        FlipController(_xVelocity);
    }
    #endregion
    #region Collision
    public virtual bool IsGroundDetected()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance + slopeReach, groundLayer);

        if (!hit || IsPassing(hit.collider))
            return false;

        if (hit.distance <= groundCheckDistance)
            return true;

        // Ground further down only counts when a slope leads there
        if (!IsSlope(hit.normal) && !IsOnSlope())
            return false;

        float slopeAllowance = Mathf.Abs(groundCheck.position.x - bodyCollider.bounds.center.x) + bodyCollider.bounds.extents.x * .45f + .05f;
        return hit.distance <= groundCheckDistance + slopeAllowance;
    }
    public virtual bool IsWallDetected()
    {
        RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, Vector2.right * facingDirection, wallCheckDistance, groundLayer);

        return hit && !IsSlope(hit.normal) && !hit.collider.usedByEffector;
    }

    #region Slopes and platforms
    private const float slopeReach = 1.5f;
    private const float stickToGroundDistance = .4f;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private bool isHeldOnSlope;
    private float gravityBeforeHold;

    private const float tiltSpeed = 400;
    private float spriteTilt;
    private Vector3 spritePosition;
    private Vector3 attackCheckPosition;

    // The platform this character is falling through right now, see Player.TryDropThroughPlatform
    protected Collider2D platformToIgnore;

    // Steeper than 60 degrees is a wall
    private static bool IsSlope(Vector2 _normal) => _normal.y > .5f && _normal.y < .98f;

    // Platforms are only solid from above
    private bool IsPassing(Collider2D _ground) => _ground == platformToIgnore || (_ground.usedByEffector && rigidBody.velocity.y > .1f);

    // The surface the body would land on within the given distance, walls do not count
    protected bool FindGroundBelow(float _distance, out RaycastHit2D _ground)
    {
        _ground = default;

        if (!bodyCollider.enabled)
            return false;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayer);
        filter.SetNormalAngle(30, 150);

        int amount = bodyCollider.Cast(Vector2.down, filter, groundHits, _distance);

        for (int i = 0; i < amount; i++)
        {
            if (!IsPassing(groundHits[i].collider) && (!_ground || groundHits[i].distance < _ground.distance))
                _ground = groundHits[i];
        }

        return _ground;
    }

    public bool IsOnSlope() => GetSlopeAngle(.1f) != 0;

    // In degrees: above zero climbs to the right, below zero climbs to the left, zero is flat ground or air
    protected float GetSlopeAngle(float _distance)
    {
        if (!FindGroundBelow(_distance, out RaycastHit2D ground) || !IsSlope(ground.normal))
            return 0;

        return Mathf.Atan2(-ground.normal.x, ground.normal.y) * Mathf.Rad2Deg;
    }

    // Walks along the ground, up and down slopes, without hopping off at the top
    public void SetGroundVelocity(float _speed)
    {
        if (isKnockedBack)
            return;

        MoveAlongGround(_speed);
        FlipController(_speed);
    }

    protected void MoveAlongGround(float _speed)
    {
        Vector2 velocity = new Vector2(_speed, rigidBody.velocity.y);

        if (FindGroundBelow(stickToGroundDistance, out RaycastHit2D ground))
        {
            velocity = new Vector2(ground.normal.y, -ground.normal.x) * _speed;

            if (ground.distance > .03f)
                velocity.y -= Mathf.Min(ground.distance / Time.fixedDeltaTime, 10);
        }

        rigidBody.velocity = velocity;
    }

    protected virtual void LateUpdate()
    {
        HoldOnSlope();
        TiltWithSlope();
    }

    // Turns the sprite around the feet to match the slope, the attack point turns with it
    private void TiltWithSlope()
    {
        float previousTilt = spriteTilt;
        spriteTilt = Mathf.MoveTowards(spriteTilt, GetSlopeAngle(.3f), tiltSpeed * Time.deltaTime);

        if (spriteTilt == 0 && previousTilt == 0)
            return;

        // The rounded bottom of the collider touches a slope beside the feet, so the feet hang a little above it
        bool isWide = bodyCollider.size.x > bodyCollider.size.y;
        float radius = Mathf.Min(bodyCollider.size.x, bodyCollider.size.y) / 2;
        float halfWidth = isWide ? bodyCollider.size.x / 2 - radius : 0;
        float tilt = Mathf.Abs(spriteTilt) * Mathf.Deg2Rad;
        float gap = radius * (1 / Mathf.Cos(tilt) - 1) + halfWidth * Mathf.Tan(tilt);

        Vector3 feet = bodyCollider.offset + Vector2.down * bodyCollider.size.y / 2;
        Vector3 ground = feet + Vector3.down * gap;
        Quaternion rotation = Quaternion.Euler(0, 0, spriteTilt * Mathf.Sign(transform.right.x));

        animator.transform.localRotation = rotation;
        animator.transform.localPosition = ground + rotation * (spritePosition - feet);
        attackCheck.localPosition = ground + rotation * (attackCheckPosition - feet);
    }

    // Characters that may stand still on a slope, the others slide down
    protected virtual bool CanRestOnSlope() => true;

    // Gravity slowly drags anyone standing still down a slope, so it is switched off until they move again
    private void HoldOnSlope()
    {
        bool shouldHold = !isKnockedBack && CanRestOnSlope() && rigidBody.velocity.sqrMagnitude < .5f && IsOnSlope();

        if (!shouldHold)
        {
            ReleaseFromSlope();
            return;
        }

        if (!isHeldOnSlope)
        {
            isHeldOnSlope = true;
            gravityBeforeHold = rigidBody.gravityScale;
            rigidBody.gravityScale = 0;
        }

        rigidBody.velocity = Vector2.zero;
    }

    // Has to be called before anything else changes the gravity of this character
    public void ReleaseFromSlope()
    {
        if (!isHeldOnSlope)
            return;

        isHeldOnSlope = false;
        rigidBody.gravityScale = gravityBeforeHold;
    }
    #endregion

    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance));
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckDistance * facingDirection, wallCheck.position.y));
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }
    #endregion
    #region Flip
    public virtual void Flip()
    {
        facingDirection = facingDirection * -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);

        if(onFlipped != null)
            onFlipped();
    }

    public virtual void FlipController(float _x)
    {
        if (_x > 0 && !facingRight)
            Flip();
        else if (_x < 0 && facingRight)
            Flip();
    }

    public virtual void SetDefaultFacingDirection(int _direction)
    {
        facingDirection = _direction;

        if (facingDirection == -1)
            facingRight = false;
    }
    #endregion

    

    public virtual void Die()
    {

    }
}
