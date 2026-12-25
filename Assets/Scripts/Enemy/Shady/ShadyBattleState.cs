// Runs at the player and blows itself up in range
public class ShadyBattleState : EnemyBattleState
{
    private Enemy_Shady enemy;
    private float defaultSpeed;

    public ShadyBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Shady _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        defaultSpeed = enemy.moveSpeed;
        enemy.moveSpeed = enemy.battleStateMoveSpeed;

        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();

        enemy.moveSpeed = defaultSpeed;
    }

    protected override void OnPlayerDetected(float _distance)
    {
        if (_distance < enemy.attackDistance)
            enemy.stats.KillEntity(); // this enteres dead state which triggers explosion + drop items and souls
    }
}
