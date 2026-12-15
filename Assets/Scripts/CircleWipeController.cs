using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/*
 * Classe responsável por controlar as transições entre cenad através de uma animação de Circle Wipe.
 * Gere a animação de entrada e saída da transição e o carregamento da nova cena,
 * mantendo o objeto de transição entre cenas.
 */
public class CircleWipeController : MonoBehaviour
{
    public static CircleWipeController Instance;
    
    private Animator animator;

    [SerializeField] private CanvasGroup canvasGroup;
    
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(transform.parent.gameObject);
        animator = GetComponent<Animator>();
    }
    
<<<<<<< Updated upstream:Assets/Scripts/CircleWipeController.cs
    /*
     * Recebe o nome da cena de destino e inicia a coroutine responsável por executar a animação
     * e carregar a cena.
     */
=======

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        canvasGroup.alpha = 0f;
        SceneManager.LoadScene("MainMenu");
    }

>>>>>>> Stashed changes:Assets/Scripts/TransitionController.cs
    public void LoadWithCircleWipe(string scene_name)
    {
        StartCoroutine(CircleWipe(scene_name));
    } 

    //Executa a animação de transição entre cenas.
    private IEnumerator CircleWipe(string scene_name)
    {
        animator.SetTrigger("WipeIn");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(scene_name);
        animator.SetTrigger("WipeOut");
    }
}
