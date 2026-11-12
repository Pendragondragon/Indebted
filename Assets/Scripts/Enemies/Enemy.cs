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
    
    public Animator animator;

    private bool player_found;
    private bool taken_damage;
    [SerializeField] private Transform player;
    [SerializeField] private int attack_damage;
    [SerializeField] private PlayerHP player_health;
    //public static event Action<Enemy> OnEnemyKilled;
    
    public int MaxHealth = 100;
    public float Health;
    
    [SerializeField]
    private EnemyHP healthBarEnemy;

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

        Health = MaxHealth;

        if (healthBarEnemy != null)
        {
            healthBarEnemy.SetMaxHealth(MaxHealth);
            healthBarEnemy.SetHealth(Health);
        }
        else
        {
            Debug.LogWarning("HealthBarEnemy reference is missing on Enemy!");
        }
    }
    
    private void FixedUpdate()
    {
        if (player_found || taken_damage)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        } 
        Attacking();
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
            RaycastHit2D player_info = Physics2D.Raycast(player_check_transform.position, Vector2.right, 1.0f);
            if (player_info.collider != null && player_info.collider.CompareTag("Player"))
            {
                player_found = true;
                StartCoroutine(AttackPlayer());
            }
            else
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
        animator.SetBool("Attacking", true);
        yield return new WaitForSeconds(2.0f);
    }
}