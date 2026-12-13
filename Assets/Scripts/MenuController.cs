using System;
using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Classe responsável pela gestão dos menus de atributos e estatísticas e de habilidades.
 * Controla a abrir e fechar dos menus através da tecla de input atribuido a cada um.
 */
public class MenuController : MonoBehaviour
{
    public PlyActions actions;
    private GameObject progression_menu;
    private GameObject skills_menu;
    [SerializeField] private SkillsTree skills_tree;

    private bool is_prog_open;
    private bool is_skill_open;
    public bool is_menu_open => is_prog_open || is_skill_open;
    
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
    
    void Start()
    {
      progression_menu = GameObject.Find("ProgressionMenu");  
      progression_menu.SetActive(false);
      skills_menu = GameObject.Find("SkillsMenu");
      skills_menu.SetActive(false);
    }

    //Controla o abrir e fechar do menu de atributos e estatísticas.
    private void OpenProgressionMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = progression_menu.activeSelf;
            progression_menu.SetActive(!state);
            is_prog_open = !state;
        }
    }

    /*
     * Controla o abrir e fechar do menu de habilidades.
     * Atualiza os pontos de habilidade através do SkillsTree.
     */
    private void OpenSkillMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = skills_menu.activeSelf;
            skills_menu.SetActive(!state);
            skills_tree.RefreshPoints();
            is_skill_open = !state;
        }
    }
    
}
