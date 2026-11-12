using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SkillsTree : MonoBehaviour
{
    [SerializeField] private ProgressionMenu  progression_menu;
    [SerializeField] private TMP_Text points_text;
    
    private Attributes base_attributes => progression_menu.base_attributes;
    
    public void DashSkill()
    {
        if (!Skills.Instance.IsUnlocked(Skills.Skill.Dash) && base_attributes.dexterity >= 14 && progression_menu.available_points > 0)
        {
            Debug.Log("Unlocked");
            progression_menu.available_points--;
            Skills.Instance.UnlockSkill(Skills.Skill.Dash);
            RefreshPoints();
            progression_menu.RefreshUI();
        }
    }

    public void GriffinStrikeSkill()
    {
        if (!Skills.Instance.IsUnlocked(Skills.Skill.GriffinStrike) &&base_attributes.strength >= 13 && progression_menu.available_points > 0)
        {
            progression_menu.available_points--;
            Skills.Instance.UnlockSkill(Skills.Skill.GriffinStrike);
            RefreshPoints();
            progression_menu.RefreshUI();
        }
    }

    public void RefreshPoints()
    {
        points_text.text = progression_menu.available_points.ToString();
    }
    
}
