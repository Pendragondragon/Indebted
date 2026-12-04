using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsClose : MonoBehaviour
{
    public void MainMenuScene()
    {
        TransitionController.Instance.LoadWithCircleWipe("MainMenu");
    }
}