using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsClose : MonoBehaviour
{
    public void MainMenuScene()
    {
        CircleWipeController.Instance.LoadWithCircleWipe("MainMenu");
    }
}