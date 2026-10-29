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

    public static event Action<Enemy> OnEnemyKilled;
    [SerializeField] float health, maxHealth = 3f;

    [SerializeField] MinionHP healthBar;
    private Transform target; // Added declaration for player target

    private void Awake()
    {
        // Fixed method name to GetComponentInChildren
        healthBar = GetComponentInChildren<MinionHP>();
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = 2.0f;
        moving_right = true;
        ground_check_layer = LayerMask.GetMask("Ground");

        health = maxHealth;
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(health, maxHealth);
        }

        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            target = playerObj.transform;
        }
    }

    private void FixedUpdate()
    {
       rb.linearVelocity = new Vector2((moving_right ? 1 : -1) * speed, rb.linearVelocity.y);
       RaycastHit2D ground_info = Physics2D.Raycast(ground_check_transform.position, Vector2.down, 1.0f, ground_check_layer);

       if (ground_info.collider == false)
       {
           Flip();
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

    void Attacking()
    { 
        RaycastHit2D player_info = Physics2D.Raycast(player_check_transform.position, Vector2.right, 1.0f);
        if (player_info.collider != null && player_info.collider.CompareTag("Player"))
        {
            animator.SetBool("Attacking", true);   
        }
        else
        {
            animator.SetBool("Attacking", false);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(health, maxHealth);
        }

        /*if (health <= 0)
        {
            Die();
        }*/
    }

}