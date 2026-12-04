using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    public static TransitionController Instance;
    
    private Animator animator;
    
    
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(transform.parent.gameObject);
        animator = GetComponent<Animator>();
    }
    

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadWithCircleWipe(string scene_name)
    {
        StartCoroutine(CircleWipe(scene_name));
    } 

    private IEnumerator CircleWipe(string scene_name)
    {
        animator.SetTrigger("WipeIn");
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(scene_name);
        animator.SetTrigger("WipeOut");
    }
}
