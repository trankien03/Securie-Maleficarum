using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI skillDescription;
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillCost;
    
    public void ShowToolTip(string _skillDescription,string _skillName,int _price)
    {
        if (Input.GetKey(KeyCode.LeftControl))
            return; // this hides tooltip if you hide left control

        skillName.text = _skillName;
        skillDescription.text = _skillDescription;
        skillCost.text = _price > 0 ? _price + " gold" : "Free";

        gameObject.SetActive(true);
        AdjustPosition();
    }

    public void HideToolTip()
    {
        gameObject.SetActive(false);
    }
 
}
