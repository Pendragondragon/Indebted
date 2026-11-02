using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    public float Width, Height;
    public int Health, MaxHealth;
    
    [SerializeField]
    private RectTransform healthBar;
    
    [SerializeField] private TMP_Text health_text;
    
    public void SetMaxHealth(int maxHealth)
    {
        int difference = maxHealth - Health;
        MaxHealth +=  difference;
        SetHealth(difference);
        health_text.SetText(MaxHealth.ToString());
    }

    public void SetHealth(int health)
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