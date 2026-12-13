using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
#endif

/*
 * Classe responsável pela gestão das opções gerais do jogo.
 * Controla o modo de ecrã completo, o menu de pausa, a gravação do progresso e a navegação entre cenas.
 * Gere também a associação automática dos botões da interface as respetivas funcionalidades
 * e mantém a sua instância ativa durante as mudanças de cena.
 */
public class EscFullscreen : MonoBehaviour
{
    public static EscFullscreen Instance { get; private set; }

    [SerializeField] private int windowedWidth = 1280;
    [SerializeField] private int windowedHeight = 720;
    [SerializeField] private string optionsSceneName = "OptionMenu";
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string pausePanelObjectName = "PausePanel";
    
    [SerializeField] private string resumeButtonName = "Resume";
    [SerializeField] private string saveButtonName = "Save";
    [SerializeField] private string controlsButtonName = "Controls";
    [SerializeField] private string mainMenuButtonName = "MainMenu";
    [SerializeField] private string quitButtonName = "Quit";
    
    private bool isPaused;
    private bool isQuitting;
    public GameObject pausePanel;

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);
        ForceUnpausedState(clearStalePanel: true, logIfMissing: false);
    }

    private void Start()
    {
        ForceUnpausedState(clearStalePanel: false, logIfMissing: false);
        BindSceneButtons();
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private void OnDisable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }

    private void OnDestroy()
    {
        if (Instance == this && !isQuitting)
        {
            Instance = null;
        }
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ForceUnpausedState(clearStalePanel: true, logIfMissing: false);
        BindSceneButtons();
    }

    /*
     * Procura todos os botões existentes nas cenas carregadas.
     * Associa cada botão à respetiva funcionalidade através do nome do objeto.
     */
    private void BindSceneButtons()
    {
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        BindMatchingButton(allButtons, resumeButtonName, new[] { "Resume", "ResumeButton" }, ResumeGame);
        BindMatchingButton(allButtons, saveButtonName, new[] { "Save", "SaveButton" }, SaveGame);
        BindMatchingButton(allButtons, controlsButtonName, new[] { "Controls", "Options", "OptionsButton" }, LoadOptionsScene);
        BindMatchingButton(allButtons, mainMenuButtonName, new[] { "MainMenu", "MainMenuButton", "Main Menu" }, LoadMainMenuScene);
        BindMatchingButton(allButtons, quitButtonName, new[] { "Quit", "QuitButton" }, QuitGame);
    }

    /*
     * Compara o nome de um objeto com um nome e uma lista de nomes alternativos.
     * Devolve verdadeiro caso encontre uma correspondência.
     */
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

    /*
     * Associa uma ação a todos os botões cujos nomes correspondam.
     * No Unity Editor, remove referências persistentes dos eventos dos botões.
     */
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
                    }
                }
                EditorUtility.SetDirty(btn);
#endif

                btn.onClick.RemoveListener(action);
                btn.onClick.AddListener(action);
            }
        }
        
    }

    /*
     * Garante que o jogo não fica em pausa.
     * Procura o painel de pausa na cena atual, caso seja necessário, e desativa-o se for encontrado.
     */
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
                    break;
                }
            }
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        isPaused = false;
        Time.timeScale = 1f;
        PauseController.SetPause(false);
    }

    /*
     * Verifica os comandos associados as teclas.
     * Quando a tecla Escape é pressionada, alterna entre o modo de ecrã completo e o modo de janela.
     * Quando o comando Pause é recebido, verifica o estado atual do painel de pausa e
     * executa PauseGame() ou ResumeGame().
     */
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool nextFullscreen = !Screen.fullScreen;
            SetFullscreen(nextFullscreen);
        }

        if (Input.GetButtonDown("Pause"))
        {
            if (pausePanel != null)
            {
                isPaused = pausePanel.activeSelf;
            }
            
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

    //Altera o modo de apresentação da aplicação.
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

    //Ativa o menu de pausa.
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
    }

    //Retoma a execução normal do jogo.
    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        isPaused = false;
        Time.timeScale = 1f;
        PauseController.SetPause(false);
    }

    /*
     * Guarda o estado atual do jogo num ficheiro JSON.
     * Regista o nome da cena ativa e o estado do modo de ecrã.
     * Procura o PlayerController para guardar a posição atual do jogador.
     * Converte os dados para JSON e escreve-os no ficheiro.
     */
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
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SaveFilePath, json);
    }

    /*
     * Procura o controlador responsável pelas transições entre cenas.
     * Primeiro verifica se existe uma instância ativa do CircleWipeController.
     * Caso não exista, procura diretamente na hierarquia de objetos, incluindo objetos inativos.
     * Devolve a referência encontrada ou null caso não exista.
     */
    private CircleWipeController GetCircleWipeController()
    {
        if (CircleWipeController.Instance != null)
        {
            return CircleWipeController.Instance;
        }

        return FindFirstObjectByType<CircleWipeController>(FindObjectsInactive.Include);
    }

    //Abre a cena do menu de opções.
    public void LoadOptionsScene()
    {
        Time.timeScale = 1f;
        isPaused = false;
        PauseController.SetPause(false);

        CircleWipeController wipe = GetCircleWipeController();
        if (wipe != null)
        {
            wipe.LoadWithCircleWipe(optionsSceneName);
        }
        else
        {
            SceneManager.LoadScene(optionsSceneName);
        }
    }

    //Regressa a cena do menu principal.
    public void LoadMainMenuScene()
    {
        Time.timeScale = 1f;
        isPaused = false;
        PauseController.SetPause(false);

        CircleWipeController wipe = GetCircleWipeController();
        if (wipe != null)
        {
            wipe.LoadWithCircleWipe(mainMenuSceneName);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    //Termina a execução do jogo.
    public void QuitGame()
    {
        #if UNITY_EDITOR
                EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}

/*
 * Estrutura responsável por armazenar dados.
 * Guarda o nome da cena, a existência e as coordenadas da posição do jogador e
 * o estado do modo de ecrã completo.
 * É utilizada pelo JsonUtility para converter os dados para o formato JSON.
 */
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