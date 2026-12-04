using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadDialogueScene()
    {
        TransitionController.Instance.LoadWithCircleWipe("DialogueScene");
    }

    public void LoadOptionsScene()
    {
        TransitionController.Instance.LoadWithCircleWipe("OptionMenu");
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