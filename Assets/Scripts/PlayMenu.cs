using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
* Classe responsável pela gestão das opções de início e carregamento de dados através do menu de jogo.
* Permite iniciar um novo jogo, carregar uma gravação anterior, regressar ao menu principal
* e encerrar a aplicação.
 */
public class PlayMenu : MonoBehaviour
{
    [SerializeField] private string newGameSceneName = "DialogueScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private static Save pendingSaveToApply;
    private static bool listenerRegistered;

    //Obtém o caminho completo do ficheiro.
    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    /*
    * Inicia um novo jogo.
    * Limpa os dados de uma eventual gravação que estivesse pendente e repõe a progressão.
     */
    public void LoadNewGameScene()
    {
        pendingSaveToApply = null;
        PlayerProgressionState.Instance.ResetState();
        LoadSceneSafe(newGameSceneName);
    }

    /*
* Carrega os daods previamente guardado.
* Verifica se existe um ficheiro de gravação e, caso exista, lê o seu conteúdo e
* converte os dados JSON para um objeto Save.
     */
    public void LoadGameScene()
    {
        if (!File.Exists(SaveFilePath))
        {
            return;
        }

        string json = File.ReadAllText(SaveFilePath);
        Save data = JsonUtility.FromJson<Save>(json);

        if (data == null || string.IsNullOrEmpty(data.savedSceneName))
        {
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

    /*
    * Verifica se existem dados de gravação pendentes e se a cena carregada corresponde
    * à cena onde o jogador guardou o progresso.
    * Caso exista uma posição guardada, procura o PlayerController na nova cena e
    * restaura a posição do jogador através das coordenadas X, Y e Z armazenadas no ficheiro de gravação.
    * Depois de aplicar os dados, limpa a gravação pendente.
     */
    private static void OnSceneLoadedApplyPlayerPosition(Scene scene, LoadSceneMode mode)
    {
        if (pendingSaveToApply == null) return;

        if (scene.name == pendingSaveToApply.savedSceneName && pendingSaveToApply.hasPlayerPosition)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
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

    /*
    * Regressa à cena do menu principal.
    * Limpa os dados de uma eventual gravação que estivesse pendente. 
     */
    public void LoadMainMenuScene()
    {
        pendingSaveToApply = null;
        LoadSceneSafe(mainMenuSceneName);
    }

    //Carrega a cena com o nome dado como argumento.
    private void LoadSceneSafe(string sceneName)
    {
        Time.timeScale = 1f;

        if (CircleWipeController.Instance != null)
        {
            CircleWipeController.Instance.LoadWithCircleWipe(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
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