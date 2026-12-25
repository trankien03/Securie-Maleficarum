using UnityEngine;
using UnityEngine.UI;

public class UI_Options : MonoBehaviour
{
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle screenShakeToggle;

    private void OnEnable()
    {
        fullscreenToggle.SetIsOnWithoutNotify(GameSettings.fullscreen);
        screenShakeToggle.SetIsOnWithoutNotify(GameSettings.screenShake);
    }

    public void ResetControls() => GameInput.ResetToDefaults();
    public void SetFullscreen(bool _isOn) => GameSettings.fullscreen = _isOn;
    public void SetScreenShake(bool _isOn) => GameSettings.screenShake = _isOn;
}
