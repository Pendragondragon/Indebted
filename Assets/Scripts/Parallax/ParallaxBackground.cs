using UnityEngine;

public class PlayerParallax : MonoBehaviour
{
    private Transform player;
    private Vector3 startPos;
    private float startPlayerX;

    [Tooltip("How fast the background moves relative to the player. 0.5 = moves at half speed in the opposite direction.")]
    public float parallaxFactor = 0.5f;

    void Start()
    {
        // Automatically find the player by tag (make sure your player has the "Player" tag)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        // Record initial positions
        startPos = transform.position;
        if (player != null)
        {
            startPlayerX = player.position.x;
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Calculate distance the player has traveled from their starting point
        float playerDeltaX = player.position.x - startPlayerX;

        // Move the background in the OPPOSITE direction (- playerDeltaX)
        float newX = startPos.x - (playerDeltaX * parallaxFactor);

        transform.position = new Vector3(newX, startPos.y, startPos.z);
    }
}