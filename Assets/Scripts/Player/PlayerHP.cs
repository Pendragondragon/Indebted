using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

/*
 * Classe responsável pela gestão da vida do jogador.
 * Controla a vida atual e máxima, aplica dano, gere a morte e a recuperação de vida após o respawn.
 * Também atualiza os elementos da interface, ativa os efeitos de dano, aplica knockback e
 * reproduz o respetivo som.
 */
public class PlayerHP : MonoBehaviour
{
    private int health, maxHealth;

    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text health_text;

    [SerializeField] private PlayerController player;

    private bool isDead;
    [SerializeField] private HitFlash hit_flash;
    [SerializeField] private Knockback knockback;

    [SerializeField] private AudioSource audioSourceHurt;
    [SerializeField] private AudioClip hurtAudio;

    public event Action<int, int> OnHealthChange;

    private void Awake()
    {
        if (player == null)
        {
            player = GetComponentInParent<PlayerController>();
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerController>();
            }
        }
    }

    private void OnEnable()
    {
        OnHealthChange += UpdateUI;
    }

    private void OnDisable()
    {
        OnHealthChange -= UpdateUI;
    }

    //Define a vida máxima do jogador.
    public void SetMaxHealth(int amount)
    {
        int previous_max_health = maxHealth;
        maxHealth = amount;

        if (maxHealth > previous_max_health || health <= 0)
        {
            health = maxHealth;
        }
        else if (health > maxHealth)
        {
            health = maxHealth;
        }

        OnHealthChange?.Invoke(health, maxHealth);
    }

    //Atualiza os elementos da interface relacionados com a vida.
    private void UpdateUI(int current, int max)
    {
        if (slider != null)
        {
            slider.maxValue = max;
            slider.value = current;
        }

        if (health_text != null)
        {
            health_text.text = current + "/" + max;
        }
    }

    /*
     * Aplica dano ao jogador.
     * Ativa o efeito de HitStop, o efeito visual de dano e o knockback.
     * Atualiza também a vida do jogador e reproduz o som de dano.
     */
    public void TakeDamage(int damage, Vector2 attacker_position)
    {
        if (HitStop.Instance != null)
        {
            HitStop.Instance.Stop(0.08f);
        }

        if (hit_flash != null)
        {
            hit_flash.OnDamage();
        }

        SetHealth(-damage);

        if (knockback != null)
        {
            knockback.ApplyKnockback(attacker_position, 1.0f, 2.0f, 0.5f);
        }

        if (audioSourceHurt != null && hurtAudio != null)
        {
            audioSourceHurt.PlayOneShot(hurtAudio);
        }
    }

    /*
     * Altera a vida atual do jogador.
     * Caso a vida chegue a zero, verifica se o jogador está no combate final.
     * Se estiver, inicia um dos finais. 
     */
    public void SetHealth(int amount)
    {
        if (isDead) return;

        health = Mathf.Clamp(health + amount, 0, maxHealth);
        OnHealthChange?.Invoke(health, maxHealth);

        if (health <= 0)
        {
            if (NarrativeManager.Instance != null)
            {
                if (NarrativeManager.Instance.IsFinalCombat())
                {
                    NarrativeManager.Instance.StartEnding(NarrativeManager.Endings.Defeat);
                }
            }

            isDead = true;

            if (player != null)
            {
                player.Death();
                player.TriggerRespawn(2.5f);
            }
        }
    }

    //Repõe a vida do jogador após o respawn.
    public void ResetHealthAfterRespawn()
    {
        isDead = false;

        if (health <= 0)
        {
            health = maxHealth / 2;
        }
        
        UpdateUI(health, maxHealth);
        OnHealthChange?.Invoke(health, maxHealth);
    }

    //Devolve a quantidade de vida do jogador
    public int GetHealth()
    {
        return health;
    }
    
}