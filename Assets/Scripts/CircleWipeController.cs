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
    
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(transform.parent.gameObject);
        animator = GetComponent<Animator>();
    }
    
    /*
     * Recebe o nome da cena de destino e inicia a coroutine responsável por executar a animação
     * e carregar a cena.
     */
    public void LoadWithCircleWipe(string scene_name)
    {
        StartCoroutine(CircleWipe(scene_name));
    }

    // Inicia a coroutine responsável por executar a animação
    public void LoadCircleWipeDialogue(Action callback)
    {
        StartCoroutine(CircleWipeDialogue(callback));
    }

    //Executa a animação de transição entre cenas.
    private IEnumerator CircleWipe(string scene_name)
    {
        animator.SetTrigger("WipeIn");
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene(scene_name);
        animator.SetTrigger("WipeOut");
    }

    //Executa a animação de transição entre a mudança de espaço na narrativa
    private IEnumerator CircleWipeDialogue(Action callback)
    {
        animator.SetTrigger("WipeIn");
        yield return new WaitForSeconds(1.0f);
        callback();
        animator.SetTrigger("WipeOut");
    }
}
