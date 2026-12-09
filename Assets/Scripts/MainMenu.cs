using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadPlayScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("PlayMenu");
    }

    public void LoadOptionsScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("OptionMenu");
    }

    public void LoadCreditsScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("CreditsMenu");
    }

    public void QuitGame()
    {
    #if UNITY_EDITOR
        // If it's in the editor, stop the play mode
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        // If it's in a built game, close the application
        Application.Quit();
    #endif
        Debug.Log("Quit.");
    }
}