using UnityEngine;

public class Pause : MonoBehaviour
{
    private bool isPaused;
    public GameObject PausePanel;

    void Start()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (PausePanel != null)
        {
            PausePanel.SetActive(false);
        }
    }

    void Update()
    {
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

    public void PauseGame()
    {
        Time.timeScale = 0f;
        if (PausePanel != null)
        {
            PausePanel.SetActive(true);
        }
        isPaused = true;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        if (PausePanel != null)
        {
            PausePanel.SetActive(false);
        }
        isPaused = false;
    }

    public void SaveGame()
    {
        SaveSystem.Save();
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