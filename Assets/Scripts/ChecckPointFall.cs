using UnityEngine;

//Classe responsável por detetar quando o jogador cai numa área de queda e inicia o respawn no respetivo checkpoint.
public class CheckPointFall : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 0.5f;
    [SerializeField] private Transform checkpointTarget;

    private PlayerController playerController;

    private void Awake()
    {
        CachePlayerController();
        ResolveCheckpointTarget();
    }

    private void CachePlayerController()
    {
        if (playerController != null)
        {
            return;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerController = playerObj.GetComponent<PlayerController>();
        }
    }

    private void ResolveCheckpointTarget()
    {
        if (checkpointTarget != null)
        {
            return;
        }

        Transform childCheckpoint = transform.Find("Checkpoint");
        if (childCheckpoint != null)
        {
            checkpointTarget = childCheckpoint;
        }
        else if (transform.childCount > 0)
        {
            checkpointTarget = transform.GetChild(0);
        }
    }

    /*
     * Chamado quando o jogador entra na área de queda.
     * Define o checkpoint correspondente a esta área de queda e inicia o respawn.
     */
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        PlayerController targetPlayer = collision.GetComponentInParent<PlayerController>();
        if (targetPlayer == null)
        {
            CachePlayerController();
            targetPlayer = playerController;
        }

        ResolveCheckpointTarget();

        if (targetPlayer != null)
        {
            if (checkpointTarget != null)
            {
                targetPlayer.SetCheckpoint(checkpointTarget.position);
            }

            targetPlayer.TriggerRespawn(respawnDelay);
        }
    }
}