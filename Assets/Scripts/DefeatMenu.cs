using UnityEngine;
using UnityEngine.SceneManagement;

public class DefeatMenu : MonoBehaviour
{
    
    public void LoadTryAgainScene()
    {
        SceneManager.LoadScene("TryAgain");
    }

    //Termina a execução do jogo.
    public void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
        Debug.Log("Quit.");
    }
}