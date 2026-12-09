using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
#endif

public class EscFullscreen : MonoBehaviour
{
    public static EscFullscreen Instance { get; private set; }

    [SerializeField] private int windowedWidth = 1280;
    [SerializeField] private int windowedHeight = 720;
    [SerializeField] private string optionsSceneName = "OptionMenu";
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string pausePanelObjectName = "PausePanel";

    [Header("Pause Button Object Names")]
    [SerializeField] private string resumeButtonName = "Resume";
    [SerializeField] private string saveButtonName = "Save";
    [SerializeField] private string controlsButtonName = "Controls";
    [SerializeField] private string mainMenuButtonName = "MainMenu";
    [SerializeField] private string quitButtonName = "Quit";

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;

    private bool isPaused;
    private bool isQuitting;
    public GameObject pausePanel;

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    private void Log(string message)
    {
        if (enableDebugLogs)
        {
            Debug.Log($"[EscFullscreen] {message}", this);
        }
    }

    private void LogWarn(string message)
    {
        if (enableDebugLogs)
        {
            Debug.LogWarning($"[EscFullscreen] {message}", this);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Log($"Duplicate instance on '{gameObject.name}' destroyed.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (transform.parent != null)
        {
            Log($"Unparenting '{gameObject.name}' from '{transform.parent.name}' so DontDestroyOnLoad works.");
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);
        Log($"Awake complete on '{gameObject.name}'. Marked DontDestroyOnLoad.");
        ForceUnpausedState(clearStalePanel: true, logIfMissing: false);
    }

    private void Start()
    {
        Log("Start running.");
        ForceUnpausedState(clearStalePanel: false, logIfMissing: false);
        BindSceneButtons();
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            Log("Subscribed to SceneManager.sceneLoaded.");
        }
    }

    private void OnDisable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Log("Unsubscribed from SceneManager.sceneLoaded.");
        }
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
        Log("Application quitting.");
    }

    private void OnDestroy()
    {
        if (Instance == this && !isQuitting)
        {
            LogWarn($"Persistent instance on '{gameObject.name}' was destroyed unexpectedly!");
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Log($"OnSceneLoaded: '{scene.name}' (mode: {mode}).");
        ForceUnpausedState(clearStalePanel: true, logIfMissing: false);
        BindSceneButtons();
    }

    private void BindSceneButtons()
    {
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Log($"Binding buttons across {allButtons.Length} total Button(s) in loaded scene(s).");

        foreach (Button btn in allButtons)
        {
            if (btn != null)
            {
                Log($"Found scene Button: '{btn.gameObject.name}' (activeInHierarchy: {btn.gameObject.activeInHierarchy}).");
            }
        }

        BindMatchingButton(allButtons, resumeButtonName, new[] { "Resume", "ResumeButton" }, ResumeGame);
        BindMatchingButton(allButtons, saveButtonName, new[] { "Save", "SaveButton" }, SaveGame);
        BindMatchingButton(allButtons, controlsButtonName, new[] { "Controls", "Options", "OptionsButton" }, LoadOptionsScene);
        BindMatchingButton(allButtons, mainMenuButtonName, new[] { "MainMenu", "MainMenuButton", "Main Menu" }, LoadMainMenuScene);
        BindMatchingButton(allButtons, quitButtonName, new[] { "Quit", "QuitButton" }, QuitGame);
    }

    private bool MatchesAnyName(string actualName, string primaryName, string[] fallbacks)
    {
        if (string.IsNullOrEmpty(actualName)) return false;

        if (!string.IsNullOrEmpty(primaryName) &&
            string.Equals(actualName.Trim(), primaryName.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (fallbacks != null)
        {
            foreach (string candidate in fallbacks)
            {
                if (!string.IsNullOrEmpty(candidate) &&
                    string.Equals(actualName.Trim(), candidate.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void BindMatchingButton(
        Button[] buttons,
        string primaryName,
        string[] fallbacks,
        UnityEngine.Events.UnityAction action)
    {
        if (buttons == null) return;

        int matchedCount = 0;

        foreach (Button btn in buttons)
        {
            if (btn != null && MatchesAnyName(btn.gameObject.name, primaryName, fallbacks))
            {
                matchedCount++;

#if UNITY_EDITOR
                for (int i = btn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                {
                    if (btn.onClick.GetPersistentTarget(i) == null)
                    {
                        UnityEventTools.RemovePersistentListener(btn.onClick, i);
                        Log($"Removed Missing persistent listener slot {i} on '{btn.gameObject.name}'.");
                    }
                }
                EditorUtility.SetDirty(btn);
#endif

                btn.onClick.RemoveListener(action);
                btn.onClick.AddListener(action);
                Log($"Bound '{action.Method.Name}' to button '{btn.gameObject.name}'.");
            }
        }

        if (matchedCount == 0)
        {
            Log($"No button matching '{primaryName}' in this scene for '{action.Method.Name}' (skipped).");
        }
    }

    private void ForceUnpausedState(bool clearStalePanel, bool logIfMissing)
    {
        if (clearStalePanel)
        {
            pausePanel = null;
        }

        if (pausePanel == null && !string.IsNullOrEmpty(pausePanelObjectName))
        {
            Transform[] allTransforms = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Transform t in allTransforms)
            {
                if (string.Equals(t.gameObject.name.Trim(), pausePanelObjectName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    pausePanel = t.gameObject;
                    Log($"Found pause panel '{pausePanel.name}'.");
                    break;
                }
            }
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
            Log($"Forced '{pausePanel.name}' inactive.");
        }
        else if (logIfMissing)
        {
            LogWarn($"Pause panel '{pausePanelObjectName}' not found when forcing unpaused state.");
        }

        isPaused = false;
        Time.timeScale = 1f;
        PauseController.SetPause(false);
        Log("Reset pause state: isPaused = false, Time.timeScale = 1, PauseController.IsGamePaused = false.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool nextFullscreen = !Screen.fullScreen;
            Log($"Escape pressed -> SetFullscreen({nextFullscreen}).");
            SetFullscreen(nextFullscreen);
        }

        if (Input.GetButtonDown("Pause"))
        {
            if (pausePanel != null)
            {
                isPaused = pausePanel.activeSelf;
            }

            Log($"Pause input pressed. Current isPaused = {isPaused}.");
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
            Log($"Fullscreen enabled ({nativeRes.width}x{nativeRes.height}).");
        }
        else
        {
            Screen.SetResolution(windowedWidth, windowedHeight, FullScreenMode.Windowed);
            Screen.fullScreen = false;
            Log($"Windowed mode enabled ({windowedWidth}x{windowedHeight}).");
        }
    }

    public void PauseGame()
    {
        if (pausePanel == null && !string.IsNullOrEmpty(pausePanelObjectName))
        {
            ForceUnpausedState(clearStalePanel: true, logIfMissing: true);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        isPaused = true;
        Time.timeScale = 0f;
        PauseController.SetPause(true);
        Log("Game paused (Time.timeScale = 0).");
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        isPaused = false;
        Time.timeScale = 1f;
        PauseController.SetPause(false);
        Log("Game resumed (Time.timeScale = 1).");
    }

    public void SaveGame()
    {
        Save data = new Save
        {
            savedSceneName = SceneManager.GetActiveScene().name,
            isFullscreen = Screen.fullScreen
        };

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            Vector3 pos = player.transform.position;
            data.hasPlayerPosition = true;
            data.playerX = pos.x;
            data.playerY = pos.y;
            data.playerZ = pos.z;
            Log($"Captured PlayerController position ({pos.x}, {pos.y}, {pos.z}).");
        }
        else
        {
            LogWarn("No PlayerController found in active scene during SaveGame().");
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SaveFilePath, json);
        Log($"Game saved to '{SaveFilePath}' (Scene: '{data.savedSceneName}').");
    }

    private CircleWipeController GetCircleWipeController()
    {
        if (CircleWipeController.Instance != null)
        {
            return CircleWipeController.Instance;
        }

        return FindFirstObjectByType<CircleWipeController>(FindObjectsInactive.Include);
    }

    public void LoadOptionsScene()
    {
        Time.timeScale = 1f;
        isPaused = false;
        PauseController.SetPause(false);

        CircleWipeController wipe = GetCircleWipeController();
        if (wipe != null)
        {
            Log($"Loading options scene '{optionsSceneName}' via CircleWipeController.");
            wipe.LoadWithCircleWipe(optionsSceneName);
        }
        else
        {
            LogWarn($"CircleWipeController not found. Loading '{optionsSceneName}' directly.");
            SceneManager.LoadScene(optionsSceneName);
        }
    }

    public void LoadMainMenuScene()
    {
        Time.timeScale = 1f;
        isPaused = false;
        PauseController.SetPause(false);

        CircleWipeController wipe = GetCircleWipeController();
        if (wipe != null)
        {
            Log($"Loading main menu scene '{mainMenuSceneName}' via CircleWipeController.");
            wipe.LoadWithCircleWipe(mainMenuSceneName);
        }
        else
        {
            LogWarn($"CircleWipeController not found. Loading '{mainMenuSceneName}' directly.");
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void QuitGame()
    {
        Log("QuitGame triggered.");
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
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