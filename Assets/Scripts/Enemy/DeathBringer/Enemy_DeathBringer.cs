using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_DeathBringer : Enemy
{
    #region States
    public DeathBringerSpellCastState spellCastState { get ; private set; }
    public DeathBringerTeleportState teleportState { get ; private set; }

    #endregion
    public bool bossFightBegun;

    [Header("Spell cast details")]
    [SerializeField] private GameObject spellPrefab;
    public int amountOfSpells;
    public float spellCooldown;
    public float lastTimeCast;
    [SerializeField] private float spellStateCooldown;
    [SerializeField] private Vector2 spellOffset;

    [Header("Teleport details")]
    [SerializeField] private BoxCollider2D arena;
    [SerializeField] private Vector2 surroundingCheckSize;
    public float chanceToTeleport;
    public float defaultChanceToTeleport = 25;

    protected override void Awake()
    {
        base.Awake();

        SetDefaultFacingDirection(-1);

        idleState = new DeathBringerIdleState(this, stateMachine, "Idle", this);

        battleState = new DeathBringerBattleState(this, stateMachine, "Move", this);
        attackState = new DeathBringerAttackState(this, stateMachine, "Attack", this);

        deadState = new EnemyDeadState(this, stateMachine, "Idle");
        spellCastState = new DeathBringerSpellCastState(this, stateMachine, "SpellCast", this);
        teleportState = new DeathBringerTeleportState(this, stateMachine, "Teleport", this);
    }

    protected override void CountDeath() => GameConditionManager.instance.AddBossDeath();

    public void CastSpell()
    {
        Player player = PlayerManager.instance.player;


        float xOffset = 0;

        if (player.rigidBody.velocity.x != 0)
            xOffset = player.facingDirection * spellOffset.x;

        Vector3 spellPosition = new Vector3(player.transform.position.x + xOffset, player.transform.position.y + spellOffset.y - 1.5f);

        GameObject newSpell = Instantiate(spellPrefab, spellPosition, Quaternion.identity);
        newSpell.GetComponent<DeathBringerSpell_Controller>().SetupSpell(stats);
    }

    public void FindPosition()
    {
        Vector3 startPosition = transform.position;

        for (int i = 0; i < 100; i++)
        {
            float x = Random.Range(arena.bounds.min.x + 3, arena.bounds.max.x - 3);
            float y = Random.Range(arena.bounds.min.y + 3, arena.bounds.max.y - 3);

            transform.position = new Vector3(x, y);
            RaycastHit2D ground = GroundBelow();

            if (!ground)
                continue;

            transform.position = new Vector3(x, y - ground.distance + (bodyCollider.size.y / 2));

            if (HasRoomToStand() && !SomethingIsAround())
                return;
        }

        transform.position = startPosition;
    }

    // Ground under both feet, otherwise the boss gets wedged at the end of a platform
    private bool HasRoomToStand()
    {
        float halfWidth = bodyCollider.bounds.extents.x;
        float halfHeight = bodyCollider.size.y / 2;

        foreach (float side in new[] { -halfWidth, halfWidth })
        {
            RaycastHit2D foot = Physics2D.Raycast(transform.position + new Vector3(side, 0), Vector2.down, halfHeight + .2f, groundLayer);

            if (!foot || Mathf.Abs(foot.distance - halfHeight) > .2f)
                return false;
        }

        return true;
    }

    private RaycastHit2D GroundBelow() => Physics2D.Raycast(transform.position, Vector2.down, 100, groundLayer);
    private bool SomethingIsAround() => Physics2D.BoxCast(transform.position, surroundingCheckSize, 0, Vector2.zero, 0, groundLayer);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y - GroundBelow().distance));
        Gizmos.DrawWireCube(transform.position, surroundingCheckSize);
    }


    public bool CanTeleport()
    {
        if (Random.Range(0, 100) <= chanceToTeleport)
        {
            chanceToTeleport = defaultChanceToTeleport;
            return true;
        }


        return false;
    }

    public bool CanDoSpellCast()
    {
        if (Time.time >= lastTimeCast + spellStateCooldown)
        {
            return true;
        }

        return false;
    }
}
