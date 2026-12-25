using UnityEngine;
using UnityEngine.UI;

public class UI_HealthBar : MonoBehaviour
{
    private Entity entity => GetComponentInParent<Entity>();
    private CharacterStats stats => GetComponentInParent<CharacterStats>();
    private RectTransform rectTransform => GetComponent<RectTransform>();
    private Slider slider;


    private void Start()
    {
        //myTransform = GetComponent<RectTransform>();
        slider = GetComponentInChildren<Slider>();

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = stats.GetMaxHealthValue();
        slider.value = stats.currentHealth;
    }

    private void OnEnable()
    {
        entity.onFlipped += FlipUI;
        stats.onHealthChanged += UpdateHealthUI;
    }

    private void OnDisable()
    {
        if(entity !=null)
            entity.onFlipped -= FlipUI;

        if(stats != null)
            stats.onHealthChanged -= UpdateHealthUI;
    }
    private void FlipUI() => rectTransform.Rotate(0, 180, 0);
}
