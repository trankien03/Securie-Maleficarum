using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (GameInput.GetDown(GameAction.Jump) && player.HasJustLeftGround())
        {
            stateMachine.ChangeState(player.jumpState);
            return;
        }


        if (player.IsWallDetected())
            stateMachine.ChangeState(player.wallSlideState);

        if(player.IsGroundDetected())
            stateMachine.ChangeState(player.idleState);

        if (xInput != 0) 
            player.SetVelocity(player.moveSpeed * .8f * xInput, rigidBody.velocity.y);
    }
}
