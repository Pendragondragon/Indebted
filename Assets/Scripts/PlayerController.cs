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

    public float MaxHealth = 100f; // Default max health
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

        // Initialize Health to MaxHealth at start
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

        if (Input.GetKeyDown("k")){
            SetHealth(-5f);
        }

        if (Input.GetKeyDown("l"))
        {
            SetHealth(5f);
        }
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