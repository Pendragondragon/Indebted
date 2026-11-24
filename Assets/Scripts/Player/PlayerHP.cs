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

    public void SetHealth(int amount)
    {
        health += amount;

        if (health > maxHealth)
        {
            health = maxHealth;
            
        }else if (health <= 0)
        {
            health = 0;
            player.Death();
            StartCoroutine(LoadDefeatSceneDelay(1.5f));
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

    private IEnumerator LoadDefeatSceneDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadDefeatScene();
    }

    public void LoadDefeatScene()
    {
        SceneManager.LoadScene("Defeat");
    }
    
}