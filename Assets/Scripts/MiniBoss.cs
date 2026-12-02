using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiniBoss : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed;
    private bool moving_right;
    private Animator animator;
    private Collider2D col;
    [SerializeField] private Collider2D fight_trigger;
    
    private bool fight_started;
    private bool is_dead;
    private bool is_attacking;
    [SerializeField] private Transform player;
    private int attack_damage;
    private float attack_range;
    private bool can_attack = true;
    [SerializeField] private PlayerHP player_health;
    
    [SerializeField] private int MaxHealth = 100;
    private float Health;
    [SerializeField] private GameObject health_panel ;
    [SerializeField] private TMP_Text health_text;
    [SerializeField] private Slider health_slider;
    
    private HitFlash hit_flash;
    private Knockback knockback;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col =  GetComponent<Collider2D>();
        hit_flash = GetComponent<HitFlash>();
        knockback = GetComponent<Knockback>();
        animator = GetComponent<Animator>();
    }
    
    void Start()
    {
        speed = 2.0f;
        attack_damage = 5;
        attack_range = 3.0f;
        moving_right = true;
        is_attacking = false;
        
        Health = MaxHealth;
        health_panel.SetActive(false);
       
    }
    
    private void FixedUpdate()
    {
        if (!fight_started || is_dead || knockback.IsStunned())
        {
            return;
        }
        
        ChasePlayer();
        Attacking();
    }
    
    void Flip()
    {
        moving_right = !moving_right;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    
    
    void Attacking()
    { 
       float distance = Mathf.Abs(player.position.x - transform.position.x);
       
       if(distance <= attack_range && !is_attacking && can_attack)
       {
           StartCoroutine(AttackPlayer());
       }
    }
    
    public void TakeDamage(float damageAmount, Vector2 attacker_position)
    {
        hit_flash.OnDamage();
        knockback.ApplyKnockback(attacker_position, 1.0f, 2.0f,0.5f);
        SetHealth(-damageAmount);
        
    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);
        UpdateHealthUI();

        if (Health <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        health_slider.maxValue = MaxHealth;
        health_slider.value = Health;
        health_text.text = MaxHealth + "/" + Health;
    }
    
    private void Die()
    {
        if (is_dead)
        {
            return;
        }
        animator.SetTrigger("Death");
        is_dead = true;
        fight_started = false;
        col.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        fight_trigger.enabled = false;
        health_panel.SetActive(false);
    }

    public void DeathAnimationFinished()
    {
        NarrativeManager.Instance.CombatCompleted();
    }
    
    private void ChasePlayer()
    {
        float distance = player.position.x - transform.position.x;
        bool turn = distance > 0;
        
        if(turn != moving_right)
        {
            Flip();
        }

        if (Mathf.Abs(distance) <= attack_range || is_attacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }
        
        rb.linearVelocity = new Vector2((turn ? 1 : -1) * speed, rb.linearVelocity.y);
        
    }

    private void StartFight()
    {
        fight_started = true;
        health_panel.SetActive(true);
        UpdateHealthUI();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !fight_started && !is_dead)
        {
            player = other.transform;
            StartFight();
        }
    }

    public void DamageToPlayer()
    {
        if (is_dead)
        {
            return;
        }
        
        float distance = Mathf.Abs(player.position.x - transform.position.x);
        if (distance <= attack_range)
        {
            player_health.TakeDamage(attack_damage, transform.position);    
        }
        
    }

    private IEnumerator AttackPlayer()
    {
        is_attacking = true;
        can_attack = false;
        animator.SetBool("Attacking", true);
        yield return new WaitForSeconds(0.35f);
        is_attacking = false;
        animator.SetBool("Attacking", false);
        yield return new WaitForSeconds(1.0f);
        can_attack  = true;
    }
    
}
