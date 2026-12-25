using UnityEngine;

// Waits for idleTime, then walks
public class EnemyIdleState : EnemyGroundedState
{
    private const int noSound = -1;
    private readonly int exitSound;

    public EnemyIdleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, int _exitSound = noSound) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        exitSound = _exitSound;
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = enemyBase.idleTime;
    }

    public override void Exit()
    {
        base.Exit();

        if (exitSound != noSound)
            AudioManager.instance.PlaySFX(exitSound, enemyBase.transform);
    }

    public override void Update()
    {
        base.Update();

        if (enemyBase.IsOnSlope())
            enemyBase.SetZeroVelocity();

        if (stateTimer < 0)
            stateMachine.ChangeState(enemyBase.moveState);
    }
}
