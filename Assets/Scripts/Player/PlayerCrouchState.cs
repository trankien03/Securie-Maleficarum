using UnityEngine;

// Kneels while the crouch key is held. Crouch and jump together drop through a platform
public class PlayerCrouchState : PlayerState
{
    public PlayerCrouchState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.SetZeroVelocity();
        player.SetCrouchCollider(true);
    }

    public override void Exit()
    {
        base.Exit();

        player.SetCrouchCollider(false);
    }

    public override void Update()
    {
        base.Update();

        if (!player.IsOnGround())
        {
            stateMachine.ChangeState(player.airState);
            return;
        }

        if (!player.SlideDownSlope())
            player.SetZeroVelocity();

        player.FlipController(xInput);

        if (GameInput.GetDown(GameAction.Jump) && player.TryDropThroughPlatform())
        {
            player.UseUpJump();
            stateMachine.ChangeState(player.airState);
            return;
        }

        if (!player.CanStandUp())
            return;

        if (GameInput.GetDown(GameAction.Jump))
            stateMachine.ChangeState(player.jumpState);
        else if (GameInput.GetDown(GameAction.Attack))
            stateMachine.ChangeState(player.primaryAttackState);
        else if (!GameInput.Get(GameAction.Crouch))
            stateMachine.ChangeState(player.idleState);
    }
}
