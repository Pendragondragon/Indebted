using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * Classe responsável pela gestão das opções no menu principal.
 * Permite navegar para o menu de jogo, menu de opções  e menu de créditos, utilizando o efeito de transição
 * Circle Wipe.
 * Também tem a opção de terminar a execução do jogo.
 */
public class MainMenu : MonoBehaviour
{
    //Carrega o menu de jogo.
    public void LoadPlayScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("PlayMenu");
    }

    //Carrega o menu de opções.
    public void LoadOptionsScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("OptionMenu");
    }

    //Carrega o menu de créditos.
    public void LoadCreditsScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("CreditsMenu");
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