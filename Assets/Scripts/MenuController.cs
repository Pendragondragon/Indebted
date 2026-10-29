using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public PlyActions actions;
    private GameObject progression_menu;

    private void Awake()
    {
        actions = new PlyActions();
    }

    void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.AttMenu.performed += OpenMenu;
    }

    private void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.AttMenu.performed -= OpenMenu;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      progression_menu = GameObject.Find("ProgressionMenu");  
      progression_menu.SetActive(false);
    }

    private void OpenMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = progression_menu.activeSelf;
            progression_menu.SetActive(!state);
        }
    }
    
}
