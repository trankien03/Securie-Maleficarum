public class Enemy_Skeleton : Enemy
{
    private const int idleExitSound = 14;

    protected override void Awake()
    {
        base.Awake();

        idleState = new EnemyIdleState(this, stateMachine, "Idle", idleExitSound);
        moveState = new EnemyMoveState(this, stateMachine, "Move");
        battleState = new EnemyBattleState(this, stateMachine, "Move");
        attackState = new EnemyAttackState(this, stateMachine, "Attack");
        stunnedState = new EnemyStunnedState(this, stateMachine, "Stunned");
        deadState = new EnemyDeadState(this, stateMachine, "Idle");
    }
}
