using UnityEngine;

// Stands still until the attack animation ends
public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    public override void Exit()
    {
        base.Exit();

        enemyBase.lastTimeAttacked = Time.time;
    }

    public override void Update()
    {
        base.Update();

        enemyBase.SetZeroVelocity();

        if (triggerCalled)
            stateMachine.ChangeState(enemyBase.battleState);
    }
}
