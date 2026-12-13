using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * Classe responsável por controlar a transição da cena do final para o
 * menu principal após a execução da animação de Fade.
 */
public class FadeController : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    
    //Regressa a cena do menu principal.
    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    
}
