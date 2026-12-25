using TMPro;
using UnityEngine;

// Shows how much gold the player has, for the menus where it can be spent
public class UI_Gold : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;

    private void OnEnable() => UpdateGold();

    private void Update() => UpdateGold();

    private void UpdateGold()
    {
        if (PlayerManager.instance != null)
            goldText.text = PlayerManager.instance.GetCurrency() + " gold";
    }
}
