using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One key in the controls list: click it, then press the new key. Esc cancels, Delete leaves it empty.
public class UI_KeyBinding : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private GameAction action;
    [SerializeField] private int slot;

    private static readonly KeyCode[] allKeys = (KeyCode[])Enum.GetValues(typeof(KeyCode));

    private bool choosing;
    private int choosingSince;
    private int endedFrame = -1;

    private void Awake() => GetComponent<Button>().onClick.AddListener(StartChoosing);

    private void OnEnable()
    {
        GameInput.onKeysChanged += UpdateText;
        UpdateText();
    }

    private void OnDisable()
    {
        GameInput.onKeysChanged -= UpdateText;

        if (choosing)
            StopChoosing();
    }

    private void StartChoosing()
    {
        // choosing a mouse button also clicks this button, that must not start it again
        if (choosing || Time.frameCount <= endedFrame + 1)
            return;

        choosing = true;
        choosingSince = Time.frameCount;
        GameInput.BeginChoosingKey();
        keyText.text = "Press a key";
    }

    private void Update()
    {
        if (!choosing || Time.frameCount <= choosingSince)
            return;

        if (Input.GetKeyDown(KeyCode.Escape) && action != GameAction.Pause)
        {
            StopChoosing();
            return;
        }

        foreach (KeyCode key in allKeys)
        {
            bool isMouse = key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6;

            if (key == KeyCode.None || key >= KeyCode.JoystickButton0 || !(isMouse ? Input.GetKeyUp(key) : Input.GetKeyDown(key)))
                continue;

            StopChoosing();
            GameInput.SetKey(action, slot, key == KeyCode.Delete ? KeyCode.None : key);
            return;
        }
    }

    private void StopChoosing()
    {
        choosing = false;
        endedFrame = Time.frameCount;
        GameInput.EndChoosingKey();
        UpdateText();
    }

    private void UpdateText()
    {
        if (!choosing)
            keyText.text = GameInput.KeyName(GameInput.GetKeyOf(action, slot), false);
    }
}
