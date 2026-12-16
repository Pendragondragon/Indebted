using System;
using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Classe responsável pela gestão dos menus de atributos e estatísticas e de habilidades.
 * Controla a abrir e fechar dos menus através da tecla de input atribuido a cada um.
 * Controla o menu/notas sobre o funcionamento dos pontos.
 */
public class MenuController : MonoBehaviour
{
    public PlyActions actions;
    private GameObject progression_menu;
    private GameObject skills_menu;
    [SerializeField] private SkillsTree skills_tree;
    [SerializeField] private GameObject points_note;
    
    private bool is_prog_open;
    private bool is_skill_open;
    public bool is_menu_open => is_prog_open || is_skill_open;
    private bool is_note_seen;
    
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
      is_note_seen = false;
      
      if (points_note != null)
      {
          points_note.SetActive(false);   
      }
      
    }

    /*
     * Controla o abrir e fechar do menu de atributos e estatísticas.
     * Se o menu/notas sobre os pontos ainda não foi aberto, ativa o menu.
     */
    private void OpenProgressionMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = progression_menu.activeSelf;
            progression_menu.SetActive(!state);
            is_prog_open = !state;

            if (points_note != null && !is_note_seen)
            {
                points_note.SetActive(true);
            }

        }
    }

    /*
     * Controla o abrir e fechar do menu de habilidades.
     * Atualiza os pontos de habilidade através do SkillsTree.
     * Se o menu/notas sobre os pontos ainda não foi aberto, ativa o menu.
     */
    private void OpenSkillMenu(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            bool state = skills_menu.activeSelf;
            skills_menu.SetActive(!state);
            skills_tree.RefreshPoints();
            is_skill_open = !state;
            
            if (points_note != null && !is_note_seen)
            {
                points_note.SetActive(true);
            }
            
        }
    }

    //Fecha o menu/notas sobre o funcionamento dos pontos
    public void CloseNote()
    {
        points_note.SetActive(false);
        is_note_seen = true;
    }
    
}
