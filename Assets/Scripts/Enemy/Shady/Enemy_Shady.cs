using UnityEngine;

public class Enemy_Shady : Enemy
{

    [Header("Shady spesifics")]
    public float battleStateMoveSpeed;

    [SerializeField] private GameObject explosivePrefab;
    [SerializeField] private float growSpeed;
    [SerializeField] private float maxSize;


    protected override void Awake()
    {
        base.Awake();

        idleState = new EnemyIdleState(this, stateMachine, "Idle");
        moveState = new EnemyMoveState(this, stateMachine, "Move");
        battleState = new ShadyBattleState(this, stateMachine, "MoveFast", this);
        stunnedState = new EnemyStunnedState(this, stateMachine, "Stunned");
        deadState = new ShadyDeadState(this, stateMachine, "Dead", this);
    }

    public override void AnimationSpecialAttackTrigger()
    {
        GameObject newExplosive = Instantiate(explosivePrefab, attackCheck.position, Quaternion.identity);
        newExplosive.GetComponent<Explosive_Controller>().SetupExplosive(stats, growSpeed, maxSize, attackCheckRadius);

        bodyCollider.enabled = false;
        ReleaseFromSlope();
        rigidBody.gravityScale = 0;

        
    }

    public void SelfDestroy() => Destroy(gameObject);

}
