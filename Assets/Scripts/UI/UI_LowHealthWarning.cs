using UnityEngine;
using UnityEngine.UI;

// The edges of the screen pulse red when the player is close to dying
public class UI_LowHealthWarning : MonoBehaviour
{
    [SerializeField] private Image edges;
    [SerializeField, Range(0, 1)] private float warningBelow = .3f;
    [SerializeField] private float pulsesPerSecond = 1.2f;
    [SerializeField, Range(0, 1)] private float strongest = .85f;

    private void Update()
    {
        CharacterStats stats = PlayerManager.instance.player.stats;
        float health = (float)stats.currentHealth / stats.GetMaxHealthValue();
        float danger = stats.isDead ? 0 : Mathf.Clamp01(1 - health / warningBelow);

        edges.enabled = danger > 0;

        if (danger <= 0)
            return;

        float pulse = .5f + .5f * Mathf.Sin(Time.time * pulsesPerSecond * 2 * Mathf.PI);
        Color color = edges.color;
        color.a = strongest * Mathf.Lerp(.45f, 1, danger) * Mathf.Lerp(.5f, 1, pulse);
        edges.color = color;
    }
}
