using TMPro;
using UnityEngine;

// Shows the key an action is on, and follows it when the player changes the key
public class UI_KeyLabel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private GameAction action;
    [SerializeField] private bool shortName;

    private void OnEnable()
    {
        GameInput.onKeysChanged += UpdateText;
        UpdateText();
    }

    private void OnDisable() => GameInput.onKeysChanged -= UpdateText;

    private void UpdateText() => keyText.text = GameInput.MainKeyName(action, shortName);
}
