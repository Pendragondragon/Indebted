using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * Classe responsável pela gestão do menu de derrota do jogador.
 * Permite regressar à cena de tentativa novamente ou terminar a execução do jogo.
 */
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