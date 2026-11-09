using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public PlyActions actions;
    private GameObject progression_menu;
    private GameObject skills_menu;
    [SerializeField] private SkillsTree skills_tree;
    
    private void Awake()
    {
        actions = new PlyActions();
    }

    void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.AttMenu.performed += OpenProgressionMenu;
        actions.Player.SkillMenu.performed += OpenSkillMenu;
    }

    private void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.AttMenu.performed -= OpenProgressionMenu;
        actions.Player.SkillMenu.performed -= OpenSkillMenu;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      progression_menu = GameObject.Find("ProgressionMenu");  
      progression_menu.SetActive(false);
      skills_menu = GameObject.Find("SkillsMenu");
      skills_menu.SetActive(false);
    }

    private void OpenProgressionMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = progression_menu.activeSelf;
            progression_menu.SetActive(!state);
            
        }
    }

    private void OpenSkillMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = skills_menu.activeSelf;
            skills_menu.SetActive(!state);
            skills_tree.RefreshPoints();
        }
    }
    
}
