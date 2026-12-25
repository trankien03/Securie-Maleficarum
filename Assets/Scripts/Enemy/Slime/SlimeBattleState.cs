using UnityEngine;

// Stops just inside attack range instead of pushing into the player
public class SlimeBattleState : EnemyBattleState
{
    public SlimeBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName) : base(_enemyBase, _stateMachine, _animBoolName)
    {
    }

    protected override void HandleMovement()
    {
        UpdateMoveDirection();

        RaycastHit2D playerHit = enemyBase.IsPlayerDetected();

        if (playerHit && playerHit.distance < enemyBase.attackDistance - .1f)
            return;

        enemyBase.SetGroundVelocity(enemyBase.moveSpeed * moveDirection);
    }
}
