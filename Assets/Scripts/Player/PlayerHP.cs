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
    [SerializeField] private HitFlash hit_flash;
    [SerializeField] private Knockback knockback;

    [SerializeField] private AudioSource audioSourceHurt;
    [SerializeField] private AudioClip hurtAudio;
    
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

    public void TakeDamage(int damage, Vector2 attacker_position)
    {
        HitStop.Instance.Stop(0.08f);
        hit_flash.OnDamage();
        SetHealth(-damage);
        knockback.ApplyKnockback(attacker_position, 1.0f, 2.0f, 0.5f);

        if (audioSourceHurt != null && hurtAudio != null)
        {
            audioSourceHurt.PlayOneShot(hurtAudio);
        }
    }

    public void SetHealth(int amount)
    {
        if (isDead) return;

        health = Mathf.Clamp(health + amount, 0, maxHealth);
        OnHealthChange?.Invoke(health, maxHealth);

        if (health <= 0)
        {
            if (NarrativeManager.Instance.IsFinalCombat())
            {
                NarrativeManager.Instance.StartEnding(NarrativeManager.Endings.Defeat);
            }
            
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