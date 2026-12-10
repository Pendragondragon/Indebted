using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed;
    private bool moving_right;
    [SerializeField] private Transform ground_check_transform;
    private LayerMask ground_check_layer;
    [SerializeField] private Transform player_check_transform;
    private LayerMask player_check_layer;
    [SerializeField] private float player_check_radius;
    [SerializeField] private Transform wall_check_transform;
    private LayerMask wall_check_layer;
    
    [SerializeField] private Animator animator;

    private bool player_found;
    private bool taken_damage;
    [SerializeField] private AudioSource audioSourceHurtE;
    [SerializeField] private AudioClip hurtEAudio;

    private bool is_attacking;
    [SerializeField] private AudioSource audioSourceAttackE;
    [SerializeField] private AudioClip attackEAudio;

    [SerializeField] private Transform player;
    [SerializeField] private int attack_damage;
    private float attack_range;
    private bool can_attack = true;
    [SerializeField] private PlayerHP player_health;
    
    [SerializeField] private int MaxHealth = 100;
    private float Health;
    
    [SerializeField] private EnemyHP healthBarEnemy;
    private HitFlash hit_flash;
    private Knockback knockback;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthBarEnemy = GetComponentInChildren<EnemyHP>();
        hit_flash = GetComponent<HitFlash>();
        knockback = GetComponent<Knockback>();
    }
    
    void Start()
    {
        ground_check_layer = LayerMask.GetMask("Ground");
        player_check_layer = LayerMask.GetMask("Player");
        wall_check_layer =  LayerMask.GetMask("Wall", "Ground");
        speed = 2.0f;
        attack_range = 1.8f;
        moving_right = true;
        is_attacking = false;
        
        Health = MaxHealth;

        if (healthBarEnemy != null)
        {
            healthBarEnemy.SetMaxHealth(MaxHealth);
            healthBarEnemy.SetHealth(Health);
        }
       
    }
    
    private void FixedUpdate()
    {
        if (knockback.IsStunned())
        {
            animator.SetBool("Walking", false);
            speed = 0.0f;
        }
        else
        {
            speed = 2.0f;
            Patrol();
        }
        
        Attacking();
        
        if (player_found || taken_damage)
        {
            ChasePlayer();
        }
        
    }
    
    void Flip()
    {
        moving_right = !moving_right;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void Patrol()
    {
        animator.SetBool("Walking", true);
        rb.linearVelocity = new Vector2((moving_right ? 1 : -1) * speed, rb.linearVelocity.y);
        RaycastHit2D ground_info = Physics2D.Raycast(ground_check_transform.position, Vector2.down, 1.0f, ground_check_layer);
        RaycastHit2D wall_info = Physics2D.Raycast(wall_check_transform.position, Vector2.right, 0.2f, wall_check_layer);
        
        if (ground_info.collider == false)
        {
            player_found = false;
            taken_damage = false;
            Flip();
        }

        if (wall_info.collider == true)
        {
            player_found = false;
            taken_damage = false;
            Flip();
        }
        
    }
    
    void Attacking()
    { 
        if (player_check_transform != null && !knockback.IsStunned())
        {
            Collider2D player_info = Physics2D.OverlapCircle(player_check_transform.position, player_check_radius, player_check_layer);
            if (player_info != null && player_info.CompareTag("Player"))
            {
                player_found = true;
                float distance = Mathf.Abs(player_check_transform.position.x - transform.position.x);
                
                if (distance <= attack_range && !is_attacking && can_attack)
                { 
                    StartCoroutine(AttackPlayer());   
                }
            }
            else if(!is_attacking)
            {
                animator.SetBool("Attacking", false);
            }
        }
    }
    
    public void TakeDamage(float damageAmount, Vector2 attacker_position)
    {
        CancelAttack();
        hit_flash.OnDamage();
        knockback.ApplyKnockback(attacker_position, 1.0f, 2.0f,0.8f);
        taken_damage = true;
        SetHealth(-damageAmount);
        
        if (audioSourceHurtE != null && hurtEAudio != null)
        {
            audioSourceHurtE.PlayOneShot(hurtEAudio);
        }
    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        if (healthBarEnemy != null)
        {
            healthBarEnemy.SetHealth(Health);
        }

        if (Health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        animator.SetTrigger("Death");
        if (rb != null)
        {
            rb.simulated = false;
        }
        // Disable the box collider so the player can't keep hitting a dead enemy
        BoxCollider2D boxCol = GetComponent<BoxCollider2D>();
        if (boxCol != null)
        {
            boxCol.enabled = false;
        }
        
        enabled = false;
        Destroy(gameObject, 2.5f);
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
        
        if (Vector2.Distance(transform.position, player.position) > 2)
        {
            player_found = false;
            taken_damage = false;
        }
    }

    public void DamageToPlayer()
    {
        player_health.TakeDamage(attack_damage, transform.position);
    }

    private void CancelAttack()
    {
        StopCoroutine(AttackPlayer());
        is_attacking = false;
        can_attack = true;
        animator.SetBool("Attacking", false);

    }

    private IEnumerator AttackPlayer()
    {
        is_attacking = true;
        can_attack = false;
        animator.SetBool("Attacking", true);

        if (audioSourceAttackE != null && attackEAudio != null)
        {
            audioSourceAttackE.PlayOneShot(attackEAudio);
        }

        yield return new WaitForSeconds(0.50f);
        is_attacking = false;
        animator.SetBool("Attacking", false);
        yield return new WaitForSeconds(1.0f);
        can_attack  = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (player_check_transform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player_check_transform.position, player_check_radius);
        }

        if (wall_check_transform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(wall_check_transform.position, Vector2.right);
        }
    }
}