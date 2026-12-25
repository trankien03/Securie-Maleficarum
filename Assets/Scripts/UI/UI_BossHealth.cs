using UnityEngine;
using UnityEngine.UI;

// The large health bar of the boss, shown from the moment the fight begins until the boss is dead
public class UI_BossHealth : MonoBehaviour
{
    [SerializeField] private GameObject bar;
    [SerializeField] private Slider slider;

    private Enemy_DeathBringer boss;

    private void Start()
    {
        boss = FindObjectOfType<Enemy_DeathBringer>();
        bar.SetActive(false);
    }

    private void Update()
    {
        bool isFighting = boss != null && boss.bossFightBegun && !boss.stats.isDead;

        if (bar.activeSelf != isFighting)
            bar.SetActive(isFighting);

        if (!isFighting)
            return;

        slider.maxValue = boss.stats.GetMaxHealthValue();
        slider.value = boss.stats.currentHealth;
    }
}
