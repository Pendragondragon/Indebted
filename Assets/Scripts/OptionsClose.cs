using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * Classe responsável por controlar o regresso à cena anterior a partir do menu de opções.
 * Regista as mudanças de cena para guardar o nome da cena anterior e permite regressar a essa cena.
 * Caso não exista uma cena anterior registada, utiliza uma cena alternativa.
 */
public class OptionsClose : MonoBehaviour
{
    private static string previousSceneName;
    private static string currentSceneName;

    [SerializeField] private string fallbackSceneName = "MainMenu";

    /*
     * Executado automaticamente durante a inicialização do jogo.
     * Permite acompanhar as mudanças de cena sem necessitar de chamar manualmente este método.
     */
    [RuntimeInitializeOnLoadMethod]
    private static void InitSceneTracker()
    {
        currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

   
    //Regista a última cena visitada antes de entrar no menu de opções.
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!string.IsNullOrEmpty(currentSceneName) && currentSceneName != scene.name)
        {
            previousSceneName = currentSceneName;
        }

        currentSceneName = scene.name;
    }

    /*
     * Regressa à cena visitada antes de abrir o menu de opções.
     * Verifica se existe uma cena anterior registada e utiliza o respetivo nome como destino.
     * Caso não exista uma cena anterior, utiliza a cena alternativa.
     */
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
            SceneManager.LoadScene(targetScene);
        }
    }
}