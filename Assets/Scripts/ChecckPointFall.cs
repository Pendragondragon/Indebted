using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

//Classe responsável por detetar quando o jogador cai numa área de queda ou armadilha e inicia o respawn.
public class CheckPointFall : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 0.5f;
    PlayerController playerController;

    private void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerController = playerObj.GetComponent<PlayerController>();
        }
    }
    

    /*
     * Chamado quando o jogador entra na área.
     * Caso o jogador entre na área faz o respawn. 
     */
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && playerController != null)
        {
            playerController.TriggerRespawn(respawnDelay);
        }
    }
}
