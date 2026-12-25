using UnityEngine;

// Choices from the settings screen that are kept apart from the save file, so erasing the progress keeps them
public static class GameSettings
{
    private const string ScreenShakeKey = "setting_ScreenShake";

    public static bool screenShake
    {
        get => PlayerPrefs.GetInt(ScreenShakeKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(ScreenShakeKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    // Unity remembers the window mode between sessions by itself
    public static bool fullscreen
    {
        get => Screen.fullScreen;
        set
        {
            if (value)
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }
    }
}
