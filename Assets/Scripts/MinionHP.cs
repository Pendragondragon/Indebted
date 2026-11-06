using UnityEngine;

public class MinionHP : MonoBehaviour
{
    public float Health, MaxHealth, Width, Height;

    [SerializeField] private RectTransform healthBarEnemy;
    [SerializeField] private Transform target; // The enemy transform it follows
    [SerializeField] private Vector3 offset = new Vector3(0f, 5.0f, 0f); // Height above head

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        
        // If target isn't assigned, automatically grab the parent object (the Enemy)
        if (target == null && transform.parent != null)
        {
            target = transform.parent;
        }

        MaxHealth = 100f; // Default fallback
        Health = MaxHealth;
    }

    void Update()
    {
        // Make the health bar follow the enemy's position plus the offset
        if (target != null)
        {
            transform.position = target.position + offset;
        }

        // Keep the health bar facing the camera properly
        if (cam != null)
        {
            transform.rotation = cam.transform.rotation;
        }
    }

    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth;
    }

    public void SetHealth(float health)
    {
        Health = health;
        
        if (MaxHealth <= 0) return;

        float percentage = Health / MaxHealth;
        float newWidth = percentage * Width;

        if (healthBarEnemy != null)
        {
            healthBarEnemy.sizeDelta = new Vector2(newWidth, Height);
        }
    }
}