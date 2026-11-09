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
        if (base_attributes.dexterity >= 14 && progression_menu.available_points > 0)
        {
            Debug.Log("Unlocked");
            progression_menu.available_points--;
            Skills.Instance.UnlockSkill(Skills.Skill.Dash);
            RefreshPoints();
            progression_menu.RefreshUI();
        }
    }

    public void RefreshPoints()
    {
        points_text.text = progression_menu.available_points.ToString();
    }
    
}
