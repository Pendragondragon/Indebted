using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsClose : MonoBehaviour
{
    private static string previousSceneName;
    private static string currentSceneName;

    [SerializeField] private string fallbackSceneName = "MainMenu";

    [RuntimeInitializeOnLoadMethod]
    private static void InitSceneTracker()
    {
        currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!string.IsNullOrEmpty(currentSceneName) && currentSceneName != scene.name)
        {
            previousSceneName = currentSceneName;
        }

        currentSceneName = scene.name;
    }

    public void MainMenuScene()
    {
        string targetScene = !string.IsNullOrEmpty(previousSceneName)
            ? previousSceneName
            : fallbackSceneName;

        if (string.IsNullOrEmpty(targetScene)) return;

        if (CircleWipeController.Instance != null)
        {
            CircleWipeController.Instance.LoadWithCircleWipe(targetScene);
        }
        else
        {
            Debug.LogWarning($"CircleWipeController.Instance is null. Loading '{targetScene}' directly.");
            SceneManager.LoadScene(targetScene);
        }
    }
}