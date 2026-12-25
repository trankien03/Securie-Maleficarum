using UnityEngine;

public class PlayerBlackholeState : PlayerState
{
    private float flyTime = .25f;
    private bool skillUsed;


    private float defaultGravity;
    public PlayerBlackholeState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();

        player.ReleaseFromSlope();
        defaultGravity = player.rigidBody.gravityScale;

        skillUsed = false;
        stateTimer = flyTime;
        rigidBody.gravityScale = 0;
        player.stats.MakeInvincible(true);
    }

    public override void Exit()
    {
        base.Exit();

        player.rigidBody.gravityScale = defaultGravity;
        player.fx.MakeTransparent(false);
        player.stats.MakeInvincible(false);
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rigidBody.velocity = new Vector2(0, 15);

        if (stateTimer < 0)
        {
            rigidBody.velocity = new Vector2(0, -.1f);

            if (!skillUsed)
            {
                if(player.skill.blackhole.CanUseSkill())
                    skillUsed = true;
            }
        }

        if (player.skill.blackhole.SkillCompleted())
            stateMachine.ChangeState(player.airState);
    }

}
