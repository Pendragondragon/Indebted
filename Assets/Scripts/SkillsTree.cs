using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SkillsTree : MonoBehaviour
{
    public ProgressionMenu  progression_menu;
    
    private Attributes base_attributes => progression_menu.base_attributes;
    
    private void Awake()
    {
        Button dash_button = transform.Find("DashButton").GetComponent<Button>();
        if (dash_button != null)
        {
            dash_button.onClick.AddListener(() =>
            {
               SkillRequirements();
            });
        }
    }

    private void SkillRequirements()
    {
        if (base_attributes.dexterity >= 14)
        {
            Debug.Log("Unlocked");
            Skills.Instance.UnlockSkill(Skills.Skill.Dash);
        }
    }
    
}
