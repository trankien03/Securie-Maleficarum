using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{


    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.skill.dash.CloneOnDash();
        stateTimer = player.dashDuration;

        player.stats.MakeInvincible(true);

    }

    public override void Exit()
    {
        base.Exit();

        player.skill.dash.CloneOnArrival();
        player.SetVelocity(0, player.IsOnGround() ? 0 : rigidBody.velocity.y);

        player.stats.MakeInvincible(false);
    }






    public override void Update()
    {
        base.Update();
        

        if (!player.IsGroundDetected() && player.IsWallDetected())
            stateMachine.ChangeState(player.wallSlideState);

        if (player.IsOnGround())
            player.SetGroundVelocity(player.dashSpeed * player.dashDirection);
        else
            player.SetVelocity(player.dashSpeed * player.dashDirection, 0);

        if (stateTimer < 0)
            stateMachine.ChangeState(player.idleState);

        player.fx.CreateAfterImage();
    }
}
