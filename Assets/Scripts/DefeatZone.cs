using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class DefeatZone : MonoBehaviour
{
    private bool isTriggered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator LoadDefeatSceneDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadDefeatScene();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTriggered)
        {
            return;
        }

        if (collision.CompareTag("Player"))
        {
            isTriggered = true;
            StartCoroutine(LoadDefeatSceneDelay(1.75f));
        }
        else{
            Debug.Log("No colision");
        }
    }

    public void LoadDefeatScene()
    {
        SceneManager.LoadScene("Defeat");
    }
}
