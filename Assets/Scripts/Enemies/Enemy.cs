using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed;
    private bool moving_right;
    public Transform ground_check_transform;
    private LayerMask ground_check_layer;
    public Transform player_check_transform;
    private LayerMask player_check_layer;
    [SerializeField] private float player_check_radius;
    
    public Animator animator;

    private bool player_found;
    private bool taken_damage;
    private bool is_attacking;
    [SerializeField] private Transform player;
    private int attack_damage;
    [SerializeField] private PlayerHP player_health;
    //public static event Action<Enemy> OnEnemyKilled;
    
    private int MaxHealth = 100;
    private float Health = 60;
    
    [SerializeField] private EnemyHP healthBarEnemy;

    private void Awake()
    {
        healthBarEnemy = GetComponentInChildren<EnemyHP>();
        if (healthBarEnemy == null)
        {
            Debug.LogWarning("MinionHP component not found in children of " + gameObject.name);
        }
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = 2.0f;
        attack_damage = 5;
        moving_right = true;
        ground_check_layer = LayerMask.GetMask("Ground");
        player_check_layer = LayerMask.GetMask("Player");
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
        Attacking();
        
        if (player_found || taken_damage)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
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
        is_attacking = false;
        rb.linearVelocity = new Vector2((moving_right ? 1 : -1) * speed, rb.linearVelocity.y);
        RaycastHit2D ground_info = Physics2D.Raycast(ground_check_transform.position, Vector2.down, 1.0f, ground_check_layer);
        
        if (ground_info.collider == false)
        {
            player_found = false;
            taken_damage = false;
            Flip();
        } 
    }
    
    void Attacking()
    { 
        if (player_check_transform != null)
        {
            Collider2D player_info = Physics2D.OverlapCircle(player_check_transform.position, player_check_radius, player_check_layer);
            if (player_info != null && player_info.CompareTag("Player"))
            {
                player_found = true;
                if (!is_attacking)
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
    
    public void TakeDamage(float damageAmount)
    {
        taken_damage = true;
        SetHealth(-damageAmount);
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
        // Stop this script from running further updates
        enabled = false;
        // Destroy the entire enemy GameObject after 3.5 seconds
        Destroy(gameObject, 0.5f);
    }
    
    
    private void ChasePlayer()
    {
        bool turn = player.position.x > transform.position.x;
        rb.linearVelocity = new Vector2((turn ? 1 : -1) * speed, rb.linearVelocity.y);
        
        if (turn != moving_right)
        {
            Flip();
        }

        if (Vector2.Distance(transform.position, player.position) > 2)
        {
            player_found = false;
            taken_damage = false;
        }
    }

    public void DamageToPlayer()
    {
        player_health.TakeDamage(attack_damage);
    }

    private IEnumerator AttackPlayer()
    {
        is_attacking = true;
        animator.SetBool("Attacking", true);
        yield return new WaitForSeconds(2.0f);
    }

    private void OnDrawGizmosSelected()
    {
        if (player_check_transform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player_check_transform.position, player_check_radius);
        }
    }
}