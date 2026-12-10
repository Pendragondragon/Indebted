using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float speed;
    private bool moving_right;
    private Animator animator;
    private Collider2D col;
    [SerializeField] private Collider2D fight_trigger;
    
    private bool fight_started;
    private bool is_dead;
    private bool is_attacking;
    private bool attacking_right;
    [SerializeField] private AudioSource audioSourceAttackB;
    [SerializeField] private AudioClip attackBAudio;

    [SerializeField] private Transform player;
    [SerializeField] private int attack_damage;
    [SerializeField] private Transform attack_transform;
    [SerializeField] private float attack_range;
    [SerializeField] private float attack_time;
    [SerializeField] private float attack_cooldown;
    
    private bool can_attack = true;
    [SerializeField] private PlayerHP player_health;
    
    [SerializeField] private int MaxHealth = 100;
    private float Health;
    [SerializeField] private GameObject health_panel ;
    [SerializeField] private TMP_Text health_text;
    [SerializeField] private Slider health_slider;

    [SerializeField] private AudioSource audioSourceHurtB;
    [SerializeField] private AudioClip hurtBAudio;
    
    private bool can_dash;
    private bool is_dashing;
    private float dashing_power;
    private float dashing_time;
    private float dashing_cooldown;
    private float dash_min_distance;
    private float dash_max_distance;
    private LayerMask ply_layer;
    [SerializeField] private bool uses_dash;
    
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
        moving_right = true;
        is_attacking = false;
        
        Health = MaxHealth;
        health_panel.SetActive(false);
        
        can_dash = true;
        dashing_power = 30.0f;
        dashing_time = 0.2f;
        dashing_cooldown = 5.0f;
        dash_min_distance = 1.0f;
        dash_max_distance = 5.0f;
        ply_layer = LayerMask.GetMask("Player");
        
    }
    
    private void FixedUpdate()
    {
        if (!fight_started || is_dead || knockback.IsStunned() || is_dashing)
        {
            return;
        }
        
        float distance = Mathf.Abs(player.position.x - transform.position.x);
        if (uses_dash && can_dash && !is_attacking && distance >= dash_min_distance && distance <= dash_max_distance)
        {
            StartCoroutine(Dash());
            return;
        }
        
        ChasePlayer();
        Attacking();
    }
    
    void Flip()
    {
        if (is_attacking)
        {
            return;
        }
        
        moving_right = !moving_right;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    
    
    void Attacking()
    { 
       float distance = Mathf.Abs(player.position.x - transform.position.x);
       
       if(!is_attacking && can_attack && PlayerInRange())
       {
           StartCoroutine(AttackPlayer());
       }
    }
    
    public void TakeDamage(float damageAmount, Vector2 attacker_position)
    {
        hit_flash.OnDamage();
        knockback.ApplyKnockback(attacker_position, 1.0f, 2.0f,0.5f);
        SetHealth(-damageAmount);
        
        if (audioSourceHurtB != null && hurtBAudio != null)
        {
            audioSourceHurtB.PlayOneShot(hurtBAudio);
        }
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
        if (is_attacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("Walk", false);
            return;
        }
        
        float distance = player.position.x - transform.position.x;
        bool turn = distance > 0;
        
        if(turn != moving_right)
        {
            Flip();
        }

        if (PlayerInRange())
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("Walk", false);
            return;
        }
        
        rb.linearVelocity = new Vector2((turn ? 1 : -1) * speed, rb.linearVelocity.y);
        animator.SetBool("Walk", true);
        
    }

    private void StartFight()
    {
        fight_started = true;
        health_panel.SetActive(true);
        UpdateHealthUI();
        animator.SetBool("Walk", true);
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
        
        if (PlayerInRange())
        {
            player_health.TakeDamage(attack_damage, transform.position);    
        }
        
    }

    private bool PlayerInRange()
    {
        Vector2 direction = attacking_right ? Vector2.right : Vector2.left;
        RaycastHit2D ray = Physics2D.Raycast(attack_transform.position, direction, attack_range, ply_layer);

        if (ray.collider == null)
        {
            return false;
        }

        return ray.collider.CompareTag("Player");
    }

    private IEnumerator AttackPlayer()
    {
        is_attacking = true;
        can_attack = false;
        attacking_right = moving_right;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        animator.SetBool("Walk", false);
        animator.SetBool("Attacking", true);

        if (audioSourceAttackB != null && attackBAudio != null)
        {
            audioSourceAttackB.PlayOneShot(attackBAudio);
        }

        yield return new WaitForSeconds(attack_time);
        is_attacking = false;
        animator.SetBool("Attacking", false);
        yield return new WaitForSeconds(attack_cooldown);
        can_attack  = true;
    }

    private IEnumerator Dash()
    {
        can_dash = false;
        is_dashing = true;
        
        float original_gravity =  rb.gravityScale;
        rb.gravityScale = 0;
        rb.linearVelocity = new Vector2(transform.localScale.x * dashing_power, 0.0f);
        
        float elapsed =  0.0f;
        int hits_applied = 0;
        while (elapsed < dashing_time)
        {
            Collider2D[] hit_ply = Physics2D.OverlapCircleAll(transform.position, 0.8f, ply_layer);
            foreach (Collider2D hit in hit_ply)
            {
                if (hit != null && hits_applied < 5)
                {
                    player_health.TakeDamage(attack_damage, transform.position);
                    hits_applied++;
                }

                if (hits_applied == 1)
                {
                    HitStop.Instance.Stop(0.08f);
                }
                
            }
            
            elapsed += Time.deltaTime;
            yield return null;    
        }
        
        rb.gravityScale = original_gravity;
        is_dashing = false;
        yield return new WaitForSeconds(dashing_cooldown);
        can_dash = true;
        
    }

    public void OnBaduDeathAnimation()
    {
        NarrativeManager.Instance.StartEnding(NarrativeManager.Endings.Victory);
    }
    
}
