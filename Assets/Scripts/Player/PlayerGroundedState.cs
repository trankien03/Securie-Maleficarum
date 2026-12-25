using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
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

        if (player.IsOnGround())
            player.RememberGround();

        if (GameInput.GetDown(GameAction.BlackHole) && player.skill.blackhole.blackholeUnlocked)
        {
            if (player.skill.blackhole.cooldownTimer > 0)
            {
                player.fx.CreatePopUpText("Cooldown!");
                return;
            }


            stateMachine.ChangeState(player.blackholeState);
        }

        if (GameInput.GetDown(GameAction.ThrowSword) && HasNoSword() && player.skill.sword.swordUnlocked)
            stateMachine.ChangeState(player.aimSwordState);

        if (GameInput.GetDown(GameAction.Parry) && player.skill.parry.parryUnlocked)
            stateMachine.ChangeState(player.counterAttackState);

        if (GameInput.GetDown(GameAction.Attack))
            stateMachine.ChangeState(player.primaryAttackState);

        if (!player.IsOnGround())
            stateMachine.ChangeState(player.airState);

        if (player.WantsToJump() && player.IsOnGround())
            stateMachine.ChangeState(player.jumpState);

        if (GameInput.Get(GameAction.Crouch) && stateMachine.currentState == this)
            stateMachine.ChangeState(player.crouchState);
    }

    private bool HasNoSword()
    {
        if (!player.sword)
        {
            return true;
        }

        player.sword.GetComponent<Sword_Skill_Controller>().ReturnSword();
        return false;
    }
}
