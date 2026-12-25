using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider slider;

    [SerializeField] private Image dashImage;
    [SerializeField] private Image parryImage;
    [SerializeField] private Image crystalImage;
    [SerializeField] private Image swordImage;
    [SerializeField] private Image blackholeImage;
    [SerializeField] private Image flaskImage;
    [SerializeField] private Image burningAxeImage;
    [SerializeField] private TextMeshProUGUI burningAxeHits;

    private SkillManager skills;


    [Header("Souls info")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private float shownGold;
    [SerializeField] private float increaseRate = 100;

    void Start()
    {
        if (playerStats != null)
        {
            playerStats.onHealthChanged += UpdateHealthUI;

            if (playerStats.currentHealth > 0)
                UpdateHealthUI();
        }

        skills = SkillManager.instance;
    }

    
    void Update()
    {
        UpdateGoldUI();

        if (GameInput.GetDown(GameAction.Dash) && skills.dash.dashUnlocked)
            SetCooldownOf(dashImage);

        if (GameInput.GetDown(GameAction.Parry) && skills.parry.parryUnlocked)
            SetCooldownOf(parryImage);

        if (GameInput.GetDown(GameAction.Crystal) && skills.crystal.crystalUnlocked)
            SetCooldownOf(crystalImage);

        if (GameInput.GetDown(GameAction.ThrowSword) && skills.sword.swordUnlocked)
            SetCooldownOf(swordImage);

        if (GameInput.GetDown(GameAction.BlackHole) && skills.blackhole.blackholeUnlocked)
            SetCooldownOf(blackholeImage);


        if (GameInput.GetDown(GameAction.Flask) && Inventory.instance.GetEquipment(EquipmentType.Flask) != null)
            SetCooldownOf(flaskImage);

        CheckCooldownOf(dashImage, skills.dash.cooldown);
        CheckCooldownOf(parryImage, skills.parry.cooldown);
        CheckCooldownOf(crystalImage, skills.crystal.cooldown);
        CheckCooldownOf(swordImage, skills.sword.cooldown);
        CheckCooldownOf(blackholeImage, skills.blackhole.cooldown);

        CheckCooldownOf(flaskImage, Inventory.instance.flaskCooldown);

        UpdateBurningAxeUI();

    }

    // While the axe burns the slot counts the hits left, the cooldown starts after the last one
    private void UpdateBurningAxeUI()
    {
        BurningAxe_Skill burningAxe = skills.burningAxe;

        burningAxeHits.text = burningAxe.isBurning ? burningAxe.hitsLeft.ToString() : "";
        burningAxeImage.fillAmount = burningAxe.isBurning ? 0 : Mathf.Clamp01(burningAxe.cooldownTimer / burningAxe.cooldown);
    }

    private void UpdateGoldUI()
    {
        if (shownGold < PlayerManager.instance.GetCurrency())
            shownGold += Time.deltaTime * increaseRate;
        else
            shownGold = PlayerManager.instance.GetCurrency();


        goldText.text = ((int)shownGold).ToString();
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = playerStats.GetMaxHealthValue();
        slider.value = playerStats.currentHealth;
    }


    private void SetCooldownOf(Image _image)
    {
        if (_image.fillAmount <= 0)
            _image.fillAmount = 1;
    }

    private void CheckCooldownOf(Image _image, float _cooldown)
    {
        if (_image.fillAmount > 0)
            _image.fillAmount -= 1 / _cooldown * Time.deltaTime;
    }


}
