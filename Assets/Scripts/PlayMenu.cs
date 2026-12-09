using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayMenu : MonoBehaviour
{
    [SerializeField] private string newGameSceneName = "DialogueScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private static Save pendingSaveToApply;
    private static bool listenerRegistered;

    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    public void LoadNewGameScene()
    {
        pendingSaveToApply = null;
        LoadSceneSafe(newGameSceneName);
    }

    public void LoadGameScene()
    {
        if (!File.Exists(SaveFilePath))
        {
            Debug.LogWarning($"No save file found at: {SaveFilePath}");
            return;
        }

        string json = File.ReadAllText(SaveFilePath);
        Save data = JsonUtility.FromJson<Save>(json);

        if (data == null || string.IsNullOrEmpty(data.savedSceneName))
        {
            Debug.LogWarning("Save file was empty or missing a scene name.");
            return;
        }

        Screen.fullScreen = data.isFullscreen;

        if (data.hasPlayerPosition)
        {
            pendingSaveToApply = data;
            if (!listenerRegistered)
            {
                SceneManager.sceneLoaded += OnSceneLoadedApplyPlayerPosition;
                listenerRegistered = true;
            }
        }
        else
        {
            pendingSaveToApply = null;
        }

        LoadSceneSafe(data.savedSceneName);
    }

    private static void OnSceneLoadedApplyPlayerPosition(Scene scene, LoadSceneMode mode)
    {
        if (pendingSaveToApply == null) return;

        if (scene.name == pendingSaveToApply.savedSceneName && pendingSaveToApply.hasPlayerPosition)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.transform.position = new Vector3(
                    pendingSaveToApply.playerX,
                    pendingSaveToApply.playerY,
                    pendingSaveToApply.playerZ
                );
            }

            pendingSaveToApply = null;
        }
    }

    public void LoadMainMenuScene()
    {
        pendingSaveToApply = null;
        LoadSceneSafe(mainMenuSceneName);
    }

    private void LoadSceneSafe(string sceneName)
    {
        Time.timeScale = 1f;

        if (CircleWipeController.Instance != null)
        {
            CircleWipeController.Instance.LoadWithCircleWipe(sceneName);
        }
        else
        {
            Debug.LogWarning($"CircleWipeController.Instance is null. Loading '{sceneName}' directly.");
            SceneManager.LoadScene(sceneName);
        }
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