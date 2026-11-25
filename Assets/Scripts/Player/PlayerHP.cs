using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    private int health, maxHealth;
    
    [SerializeField] Slider slider;
    [SerializeField] private TMP_Text health_text;

    [SerializeField] private PlayerController player;

    private bool isDead;
    
    public event Action<int,int>  OnHealthChange;

    private void OnEnable()
    {
        OnHealthChange += UpdateUI;
    }

    private void OnDisable()
    {
        OnHealthChange -= UpdateUI;
    }
    

    public void SetMaxHealth(int amount)
    {
        maxHealth =  amount;
        
        if (health <= 0)
        {
            health = maxHealth;
        }else if (health > maxHealth)
        {
            health = maxHealth;
        }
        
        OnHealthChange?.Invoke(health, maxHealth);
    }

    private void UpdateUI(int current, int max)
    {
        slider.maxValue = max;
        slider.value = current;
        
        health_text.text = current + "/" + max;
    }

    public void TakeDamage(int damage)
    {
        SetHealth(-damage);
    }

    public void SetHealth(int amount)
    {
        if (isDead) return;

        health = Mathf.Clamp(health + amount, 0, maxHealth);
        OnHealthChange?.Invoke(health, maxHealth);

        if (health <= 0)
        {
            isDead = true;
            player.Death();
            player.TriggerRespawn(1.0f);
        }
    }

    public void ResetHealthAfterRespawn()
    {
        isDead = false;
        health = maxHealth;
        UpdateUI(health, maxHealth);
        OnHealthChange?.Invoke(health, maxHealth);
    }
    
}