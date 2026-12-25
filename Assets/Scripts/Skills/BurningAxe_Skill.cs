using UnityEngine;
using UnityEngine.UI;

// Sets the axe on fire. The flames last for a number of hits, then the axe turns back to normal
public class BurningAxe_Skill : Skill
{
    [Header("Burning axe")]
    [SerializeField] private UI_SkillTreeSlot burningAxeUnlockButton;
    [SerializeField] private int amountOfHits = 12;
    [SerializeField] private int fireDamage = 20;

    public bool burningAxeUnlocked { get; private set; }
    public int hitsLeft { get; private set; }
    public bool isBurning => hitsLeft > 0;

    protected override void Start()
    {
        base.Start();

        burningAxeUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockBurningAxe);
    }

    protected override void CheckUnlock() => UnlockBurningAxe();

    private void UnlockBurningAxe()
    {
        if (burningAxeUnlockButton.unlocked)
            burningAxeUnlocked = true;
    }

    public override bool CanUseSkill() => !isBurning && base.CanUseSkill();

    public override void UseSkill()
    {
        base.UseSkill();

        hitsLeft = amountOfHits;
    }

    public void BurnTarget(CharacterStats _target) => player.stats.DoFireDamage(_target, fireDamage);

    // One swing counts as one hit, no matter how many enemies it reached
    public void CountHit()
    {
        if (!isBurning)
            return;

        hitsLeft--;

        // The cooldown starts when the flames go out
        if (!isBurning)
            cooldownTimer = cooldown;
    }
}
