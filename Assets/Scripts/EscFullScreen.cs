using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.IO;

public class EscFullscreen : MonoBehaviour
{
    private static EscFullscreen instance;

    [SerializeField] private int windowedWidth = 1280;
    [SerializeField] private int windowedHeight = 720;
    [SerializeField] private string optionsSceneName = "OptionMenu";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isPaused;
    public GameObject pausePanel;

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        ResetPauseState();
    }

    private void OnEnable()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private void OnDisable()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetPauseState();
    }

    private void ResetPauseState()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetFullscreen(!Screen.fullScreen);
        }

        if (Input.GetButtonDown("Pause"))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void SetFullscreen(bool fullscreen)
    {
        if (fullscreen)
        {
            Resolution nativeRes = Screen.currentResolution;
            Screen.SetResolution(nativeRes.width, nativeRes.height, FullScreenMode.FullScreenWindow);
            Screen.fullScreen = true;
        }
        else
        {
            Screen.SetResolution(windowedWidth, windowedHeight, FullScreenMode.Windowed);
            Screen.fullScreen = false;
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
        isPaused = true;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        isPaused = false;
    }

    public void SaveGame()
    {
        Save data = new Save
        {
            savedSceneName = SceneManager.GetActiveScene().name,
            isFullscreen = Screen.fullScreen
        };

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            Vector3 pos = player.transform.position;
            data.hasPlayerPosition = true;
            data.playerX = pos.x;
            data.playerY = pos.y;
            data.playerZ = pos.z;
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SaveFilePath, json);
        Debug.Log($"Game saved to: {SaveFilePath}");
    }

    public void LoadOptionsScene()
    {
        Time.timeScale = 1f;

        if (CircleWipeController.Instance != null)
        {
            CircleWipeController.Instance.LoadWithCircleWipe(optionsSceneName);
        }
        else
        {
            Debug.LogWarning($"CircleWipeController.Instance is null. Loading '{optionsSceneName}' directly.");
            SceneManager.LoadScene(optionsSceneName);
        }
    }

    public void LoadMainMenuScene()
    {
        Time.timeScale = 1f;

        if (CircleWipeController.Instance != null)
        {
            CircleWipeController.Instance.LoadWithCircleWipe(mainMenuSceneName);
        }
        else
        {
            Debug.LogWarning($"CircleWipeController.Instance is null. Loading '{mainMenuSceneName}' directly.");
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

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

[Serializable]
public class Save
{
    public string savedSceneName;
    public bool hasPlayerPosition;
    public float playerX;
    public float playerY;
    public float playerZ;
    public bool isFullscreen;
}