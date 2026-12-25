using UnityEngine;

// Base for idle and move: starts the fight when the player is seen or gets close
public class EnemyGroundedState : EnemyState
{
    protected Transform player;

    public EnemyGroundedState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();

        if (enemyBase.IsPlayerDetected() || Vector2.Distance(enemyBase.transform.position, player.position) < enemyBase.aggroDistance)
            stateMachine.ChangeState(enemyBase.battleState);
    }
}
