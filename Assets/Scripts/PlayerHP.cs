using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    public float Health, MaxHealth, Width, Height;

    [SerializeField]
    private RectTransform healthBar;

    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth;
    }

    public void SetHealth(float health)
    {
        Health = health;
        
        // Prevent division by zero if MaxHealth is 0
        if (MaxHealth <= 0) return;

        // Corrected calculation: Multiply percentage by Width instead of adding
        float percentage = Health / MaxHealth;
        float newWidth = percentage * Width;

        if (healthBar != null)
        {
            healthBar.sizeDelta = new Vector2(newWidth, Height);
        }
    }
}