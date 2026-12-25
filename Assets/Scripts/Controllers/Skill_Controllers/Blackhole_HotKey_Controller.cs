using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Blackhole_HotKey_Controller : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private KeyCode hotKey;
    private TextMeshProUGUI hotKeyText;

    private Transform enemyTransform;
    private Blackhole_Skill_Controller blackhole;

    public void SetupHotKey(KeyCode _newHotKey,Transform _enemyTransform, Blackhole_Skill_Controller _blackhole)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hotKeyText = GetComponentInChildren<TextMeshProUGUI>();

        enemyTransform = _enemyTransform;
        blackhole = _blackhole;

        hotKey = _newHotKey;
        hotKeyText.text = _newHotKey.ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(hotKey))
        {
            blackhole.AddEnemyToList(enemyTransform);

            hotKeyText.color = Color.clear;
            spriteRenderer.color = Color.clear;
        }
    }
}
