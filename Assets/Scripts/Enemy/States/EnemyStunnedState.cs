using UnityEngine;

// Knocked back and blinking after a successful parry
public class EnemyStunnedState : EnemyState
{
    public EnemyStunnedState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        enemyBase.fx.InvokeRepeating("RedColorBlink", 0, .1f);

        stateTimer = enemyBase.stunDuration;

        rigidBody.velocity = new Vector2(-enemyBase.facingDirection * enemyBase.stunDirection.x, enemyBase.stunDirection.y);
    }

    public override void Exit()
    {
        base.Exit();

        enemyBase.fx.Invoke("CancelColorChange", 0);
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
            stateMachine.ChangeState(enemyBase.idleState);
    }
}
