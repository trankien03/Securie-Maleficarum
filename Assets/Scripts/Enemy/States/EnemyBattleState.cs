using UnityEngine;

// Chases the player and attacks in range. Override the virtual methods for enemies that fight differently
public class EnemyBattleState : EnemyState
{
    private const float loseSightDistance = 7;

    protected Transform player;
    protected int moveDirection;

    public EnemyBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player = PlayerManager.instance.player.transform;

        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemyBase.moveState);
    }

    public override void Update()
    {
        base.Update();

        RaycastHit2D playerHit = enemyBase.IsPlayerDetected();

        if (playerHit)
        {
            stateTimer = enemyBase.battleTime;
            OnPlayerDetected(playerHit.distance);
        }
        else if (stateTimer < 0 || Vector2.Distance(player.position, enemyBase.transform.position) > loseSightDistance)
        {
            stateMachine.ChangeState(enemyBase.idleState);
        }

        HandleMovement();
    }

    protected virtual void OnPlayerDetected(float _distance)
    {
        if (_distance < enemyBase.attackDistance && enemyBase.CanAttack())
            stateMachine.ChangeState(enemyBase.attackState);
    }

    protected virtual void HandleMovement()
    {
        UpdateMoveDirection();
        enemyBase.SetGroundVelocity(enemyBase.moveSpeed * moveDirection);
    }

    protected void UpdateMoveDirection()
    {
        if (player.position.x > enemyBase.transform.position.x)
            moveDirection = 1;
        else if (player.position.x < enemyBase.transform.position.x)
            moveDirection = -1;
    }
}
