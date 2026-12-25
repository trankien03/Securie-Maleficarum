using UnityEngine;

// Patrols, turning around at walls and ledges
public class EnemyMoveState : EnemyGroundedState
{
    public EnemyMoveState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        enemyBase.SetGroundVelocity(enemyBase.moveSpeed * enemyBase.facingDirection);

        if (enemyBase.IsWallDetected() || !enemyBase.IsGroundDetected())
        {
            enemyBase.Flip();
            stateMachine.ChangeState(enemyBase.idleState);
        }
    }
}
