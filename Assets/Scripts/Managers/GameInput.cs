using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameAction
{
    MoveLeft, MoveRight, MoveDown, Jump, Crouch,
    Attack, Dash, Parry, ThrowSword, Crystal, BlackHole, BurningAxe, Flask,
    Character, Crafting, SkillTree, Options, Pause, Restart
}

// Every key the game reads goes through here, so the player can change it in the options.
// Each action can have two keys. The choices are stored with PlayerPrefs, apart from the save file.
public static class GameInput
{
    public const int KeysPerAction = 2;

    public static event Action onKeysChanged;

    private static readonly Dictionary<GameAction, KeyCode[]> defaults = new Dictionary<GameAction, KeyCode[]>
    {
        { GameAction.MoveLeft,   new[] { KeyCode.A, KeyCode.LeftArrow } },
        { GameAction.MoveRight,  new[] { KeyCode.D, KeyCode.RightArrow } },
        { GameAction.MoveDown,   new[] { KeyCode.S, KeyCode.DownArrow } },
        { GameAction.Jump,       new[] { KeyCode.Space, KeyCode.None } },
        { GameAction.Crouch,     new[] { KeyCode.C, KeyCode.None } },
        { GameAction.Attack,     new[] { KeyCode.Mouse0, KeyCode.J } },
        { GameAction.Dash,       new[] { KeyCode.LeftShift, KeyCode.K } },
        { GameAction.Parry,      new[] { KeyCode.Q, KeyCode.None } },
        { GameAction.ThrowSword, new[] { KeyCode.Mouse1, KeyCode.None } },
        { GameAction.Crystal,    new[] { KeyCode.F, KeyCode.None } },
        { GameAction.BlackHole,  new[] { KeyCode.R, KeyCode.None } },
        { GameAction.BurningAxe, new[] { KeyCode.E, KeyCode.None } },
        { GameAction.Flask,      new[] { KeyCode.Alpha1, KeyCode.None } },
        { GameAction.Character,  new[] { KeyCode.I, KeyCode.None } },
        { GameAction.Crafting,   new[] { KeyCode.B, KeyCode.None } },
        { GameAction.SkillTree,  new[] { KeyCode.M, KeyCode.None } },
        { GameAction.Options,    new[] { KeyCode.N, KeyCode.None } },
        { GameAction.Pause,      new[] { KeyCode.Escape, KeyCode.None } },
        { GameAction.Restart,    new[] { KeyCode.Z, KeyCode.None } },
    };

    private static Dictionary<GameAction, KeyCode[]> keys;

    // While a new key is being chosen the game must not react to it
    private static bool choosingKey;
    private static int choiceEndedFrame = -1;
    private static bool Blocked => choosingKey || Time.frameCount <= choiceEndedFrame;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForNewSession()
    {
        keys = null;
        onKeysChanged = null;
        choosingKey = false;
        choiceEndedFrame = -1;
    }

    #region Reading keys
    public static bool GetDown(GameAction _action) => !Blocked && AnyKey(_action, Input.GetKeyDown);
    public static bool Get(GameAction _action) => !Blocked && AnyKey(_action, Input.GetKey);
    public static bool GetUp(GameAction _action) => !Blocked && AnyKey(_action, Input.GetKeyUp);

    public static float Horizontal => (Get(GameAction.MoveRight) ? 1 : 0) - (Get(GameAction.MoveLeft) ? 1 : 0);
    public static float Vertical => Get(GameAction.MoveDown) ? -1 : 0;

    private static bool AnyKey(GameAction _action, Func<KeyCode, bool> _check)
    {
        foreach (KeyCode key in Keys[_action])
        {
            if (key != KeyCode.None && _check(key))
                return true;
        }

        return false;
    }
    #endregion

    #region Changing keys
    private static Dictionary<GameAction, KeyCode[]> Keys
    {
        get
        {
            if (keys == null)
                Load();

            return keys;
        }
    }

    public static KeyCode GetKeyOf(GameAction _action, int _slot) => Keys[_action][_slot];

    // One key does one thing: if another action was using it, that action loses it
    public static void SetKey(GameAction _action, int _slot, KeyCode _key)
    {
        if (_key != KeyCode.None)
        {
            foreach (KeyCode[] used in Keys.Values)
            {
                for (int i = 0; i < used.Length; i++)
                {
                    if (used[i] == _key)
                        used[i] = KeyCode.None;
                }
            }
        }

        Keys[_action][_slot] = _key;
        Save();
        onKeysChanged?.Invoke();
    }

    public static void ResetToDefaults()
    {
        foreach (GameAction action in defaults.Keys)
        {
            for (int i = 0; i < KeysPerAction; i++)
                PlayerPrefs.DeleteKey(PrefName(action, i));
        }

        Load();
        onKeysChanged?.Invoke();
    }

    public static void BeginChoosingKey() => choosingKey = true;

    public static void EndChoosingKey()
    {
        choosingKey = false;
        choiceEndedFrame = Time.frameCount;
    }

    private static string PrefName(GameAction _action, int _slot) => "key_" + _action + "_" + _slot;

    private static void Load()
    {
        keys = new Dictionary<GameAction, KeyCode[]>();

        foreach (KeyValuePair<GameAction, KeyCode[]> pair in defaults)
        {
            KeyCode[] loaded = new KeyCode[KeysPerAction];

            for (int i = 0; i < KeysPerAction; i++)
                loaded[i] = (KeyCode)PlayerPrefs.GetInt(PrefName(pair.Key, i), (int)pair.Value[i]);

            keys.Add(pair.Key, loaded);
        }
    }

    private static void Save()
    {
        foreach (KeyValuePair<GameAction, KeyCode[]> pair in Keys)
        {
            for (int i = 0; i < KeysPerAction; i++)
                PlayerPrefs.SetInt(PrefName(pair.Key, i), (int)pair.Value[i]);
        }

        PlayerPrefs.Save();
    }
    #endregion

    #region Names shown to the player
    // The first key that is set, for places with room for only one
    public static string MainKeyName(GameAction _action, bool _short)
    {
        foreach (KeyCode key in Keys[_action])
        {
            if (key != KeyCode.None)
                return KeyName(key, _short);
        }

        return KeyName(KeyCode.None, _short);
    }

    public static string KeyName(KeyCode _key, bool _short)
    {
        switch (_key)
        {
            case KeyCode.None: return _short ? "?" : "Not set";
            case KeyCode.Mouse0: return _short ? "LMB" : "Left click";
            case KeyCode.Mouse1: return _short ? "RMB" : "Right click";
            case KeyCode.Mouse2: return _short ? "MMB" : "Middle click";
            case KeyCode.LeftShift: return _short ? "Shift" : "Left Shift";
            case KeyCode.RightShift: return _short ? "Shift" : "Right Shift";
            case KeyCode.LeftControl: return _short ? "Ctrl" : "Left Ctrl";
            case KeyCode.RightControl: return _short ? "Ctrl" : "Right Ctrl";
            case KeyCode.LeftAlt: return _short ? "Alt" : "Left Alt";
            case KeyCode.RightAlt: return _short ? "Alt" : "Right Alt";
            case KeyCode.LeftArrow: return _short ? "Left" : "Left arrow";
            case KeyCode.RightArrow: return _short ? "Right" : "Right arrow";
            case KeyCode.UpArrow: return _short ? "Up" : "Up arrow";
            case KeyCode.DownArrow: return _short ? "Down" : "Down arrow";
            case KeyCode.Escape: return "Esc";
            case KeyCode.Return: return "Enter";
        }

        string name = _key.ToString();

        if (name.StartsWith("Alpha"))
            return name.Substring(5);

        return name.Replace("Keypad", _short ? "Num" : "Num ");
    }
    #endregion
}
