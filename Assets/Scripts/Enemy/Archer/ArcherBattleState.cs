using UnityEngine;

// Jumps away when the player gets too close, and stays in place while shooting
public class ArcherBattleState : EnemyBattleState
{
    private Enemy_Archer enemy;

    public ArcherBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Archer _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        enemy = _enemy;
    }

    protected override void OnPlayerDetected(float _distance)
    {
        if (_distance < enemy.safeDistance && CanJump())
            stateMachine.ChangeState(enemy.jumpState);

        base.OnPlayerDetected(_distance);
    }

    protected override void HandleMovement()
    {
        if (player.position.x > enemy.transform.position.x && enemy.facingDirection == -1)
            enemy.Flip();
        else if (player.position.x < enemy.transform.position.x && enemy.facingDirection == 1)
            enemy.Flip();
    }

    private bool CanJump()
    {
        if (enemy.GroundBehind() == false || enemy.WallBehind() == true)
            return false;

        if (Time.time >= enemy.lastTimeJumped + enemy.jumpCooldown)
        {
            enemy.lastTimeJumped = Time.time;
            return true;
        }

        return false;
    }
}
