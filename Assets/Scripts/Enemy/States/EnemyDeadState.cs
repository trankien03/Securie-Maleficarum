using UnityEngine;

// Freezes on the last animation, hops up and falls through the ground
public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        enemyBase.animator.SetBool(enemyBase.lastAnimBoolName, true);
        enemyBase.animator.speed = 0;
        enemyBase.bodyCollider.enabled = false;

        stateTimer = .15f;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rigidBody.velocity = new Vector2(0, 10);
    }
}
