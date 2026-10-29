using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlyActions actions;
    private float speed;
    private float jump_force;
    private float move;
    private Rigidbody2D rb;

    public Transform ground_check_transform;
    public float ground_check_radius;
    private LayerMask ground_layer;
    private bool is_grounded;
    
    public Animator animator;

    public Transform attack_check_transform; 
    public float attack_range = 0.5f;        
    public LayerMask enemy_layer;            
    public float attack_damage = 5f;         

    public float MaxHealth = 100f; 
    public float Health;
    
    [SerializeField]
    private PlayerHP healthBar;
    
    private void Awake()
    {
        actions = new PlyActions();
    }

    void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Move.performed += Movement;
        actions.Player.Jump.performed += Jumping;
        actions.Player.Attack.performed += Attacking;
        
        actions.Player.Move.canceled += Movement;
        actions.Player.Jump.canceled += Jumping;
        actions.Player.Attack.canceled += Attacking;
    }

    void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.Move.performed -= Movement;
        actions.Player.Jump.performed -= Jumping;
        actions.Player.Attack.performed -= Attacking;
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = 5.0f;
        jump_force = 12.0f;
        ground_layer = LayerMask.GetMask("Ground");
        enemy_layer = LayerMask.GetMask("Enemy"); 

        Health = MaxHealth;

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(MaxHealth);
            healthBar.SetHealth(Health);
        }
        else
        {
            Debug.LogWarning("HealthBar reference is missing on PlayerController!");
        }
    }

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsRunning", false);
            return;
        }
        
        is_grounded = Physics2D.OverlapCircle(ground_check_transform.position, ground_check_radius, ground_layer);
        rb.linearVelocityX = move * speed;
    }

    void Movement(InputAction.CallbackContext ctx)
    {
        Vector3 scale = transform.localScale;
        move = ctx.ReadValue<Vector2>().x;

        if (move != 0)
        {
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(move);
            transform.localScale = scale;
            animator.SetBool("IsRunning", true);
        }
        else
        {
            animator.SetBool("IsRunning", false);
        }
    }
    
    void Jumping(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && is_grounded)
        {
            rb.linearVelocityY = jump_force;
        }
    }

    void Attacking(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            animator.SetBool("IsAttacking", true);   

            if (attack_check_transform != null)
            {
                Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attack_check_transform.position, attack_range, enemy_layer);

                foreach (Collider2D enemyCollider in hitEnemies)
                {
                    Enemy enemyScript = enemyCollider.GetComponent<Enemy>();
                    if (enemyScript != null)
                    {
                        enemyScript.TakeDamage(attack_damage);
                    }
                }
            }
        }
        else
        {
            animator.SetBool("IsAttacking", false);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (ground_check_transform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(ground_check_transform.position, ground_check_radius);
        }

        if (attack_check_transform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attack_check_transform.position, attack_range);
        }
    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        if (healthBar != null)
        {
            healthBar.SetHealth(Health);
        }
    }
}