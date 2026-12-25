using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler ,ISaveManager
{
    private UI ui;
    private Image skillImage;

    [SerializeField] private int skillCost;
    [SerializeField] private string skillName;
    [SerializeField] private string skillNameVN;
    [TextArea]
    [SerializeField] private string skillDescription;
    [TextArea]
    [SerializeField] private string skillDescriptionVN;
    [SerializeField] private Color lockedSkillColor;

    [Header("Look")]
    [SerializeField] private string displayName; // shown to the player, skillName is the key in the save file
    [SerializeField] private Image frame;
    [SerializeField] private Color lockedFrameColor = Color.gray;
    [SerializeField] private Color unlockedFrameColor = Color.white;


    public bool unlocked;

    [SerializeField] private UI_SkillTreeSlot[] shouldBeUnlocked;
    [SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;

    private void OnValidate()
    {
        gameObject.name = "SkillTreeSlot_UI - " + skillName;
    }

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => UnlockSkillSlot());
    }

    private void Start()
    {
        skillImage = GetComponent<Image>();
        ui = GetComponentInParent<UI>();

        UpdateLook();
    }

    private void UpdateLook()
    {
        skillImage.color = unlocked ? Color.white : lockedSkillColor;

        if (frame != null)
            frame.color = unlocked ? unlockedFrameColor : lockedFrameColor;
    }

    public void UnlockSkillSlot()
    {
        if (unlocked)
            return;

        for (int i = 0; i < shouldBeUnlocked.Length; i++)
        {
            if (shouldBeUnlocked[i].unlocked == false)
            {
                Debug.Log("Cannot unlock skill");
                return;
            }
        }


        for (int i = 0; i < shouldBeLocked.Length; i++)
        {
            if (shouldBeLocked[i].unlocked == true)
            {
                Debug.Log("Cannot unlock skill");
                return;
            }
        }

        // HaveEnoughMoney also takes the money, so it has to be the last check
        if (PlayerManager.instance.HaveEnoughMoney(skillCost) == false)
            return;

        unlocked = true;
        UpdateLook();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(skillDescription, string.IsNullOrEmpty(displayName) ? skillName : displayName, skillCost);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.HideToolTip();
    }

    public void LoadData(GameData _data)
    {
        if (_data.skillTree.TryGetValue(skillName, out bool value))
        {
            unlocked = value;
        }
    }

    public void SaveData(ref GameData _data)
    {
        if (_data.skillTree.TryGetValue(skillName, out bool value))
        {
            _data.skillTree.Remove(skillName);
            _data.skillTree.Add(skillName, unlocked);
        }
        else
            _data.skillTree.Add(skillName, unlocked);
    }
}
