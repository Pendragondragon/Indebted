using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public PlyActions actions;
    private float speed;
    private float jump_force;
    [SerializeField] private AudioSource audioSourceJump;
    [SerializeField] private AudioClip jumpAudio;
    
    private float move;
    private bool can_move;
    [SerializeField] private AudioSource audioSourceMove;
    [SerializeField] private AudioClip moveAudio;

    private Rigidbody2D rb;
    private BoxCollider2D box_col;
    
    [UnityEngine.Range(0.0f, 1.0f)]private float jump_multiplier;
    private float fall_multiplier;
    private float low_jump_multiplier;
    private float default_gravity_scale;
    
    public Transform ground_check_transform;
    public float ground_check_radius;
    private LayerMask ground_layer;
    private bool is_grounded;
    
    private bool is_attacking;
    [SerializeField] private AudioSource audioSourceAttack;
    [SerializeField] private AudioClip attackAudio;

    private bool can_dash;
    private bool is_dashing;
    private float dashing_power;
    private float dashing_time;
    private float dashing_cooldown;
    [SerializeField] private Cooldown dash_cooldown_ui;
    private TrailRenderer dash_trail;
    [SerializeField] private AudioSource audioSourceDash;
    [SerializeField] private AudioClip dashAudio;
    
    private bool can_griffin_strike;
    private float griffin_strike_cooldown;
    [SerializeField] private Cooldown strike_cooldown_ui;
    [SerializeField] private AudioSource audioSourceGS;
    [SerializeField] private AudioClip gsAudio;
    
    private Animator animator;
    private Combat combat;
    private Knockback knockback;
    
    [SerializeField] private MenuController  menu;

    Vector2 checkpointPos;
    private bool isRespawning;

    [SerializeField] private PlayerHP playerHP;

    private bool isPointerOverUI;

    private void EnsureActionsCreated()
    {
        if (actions == null)
        {
            actions = new PlyActions();
        }
    }
    
    private void Awake()
    {
        EnsureActionsCreated();
        animator = GetComponent<Animator>();
        combat = GetComponent<Combat>();
        knockback = GetComponent<Knockback>();
        rb = GetComponent<Rigidbody2D>();
        box_col = GetComponent<BoxCollider2D>();
        dash_trail = GetComponent<TrailRenderer>();
    }

    void OnEnable()
    {
        EnsureActionsCreated();
        actions.Player.Enable();
        actions.Player.Move.performed += Movement;
        actions.Player.Jump.performed += Jumping;
        actions.Player.Attack.performed += Attacking;
        actions.Player.Dash.performed += Dashing;
        actions.Player.GriffinStrike.performed += UsingGriffinStrike;

        actions.Player.Attack.canceled += Attacking;
        actions.Player.Move.canceled += Movement;
        actions.Player.Jump.canceled += Jumping;
    }

    void OnDisable()
    {
        if (actions == null)
        {
            return;
        }

        actions.Player.Disable();
        actions.Player.Move.performed -= Movement;
        actions.Player.Jump.performed -= Jumping;
        actions.Player.Attack.performed -= Attacking;
        actions.Player.Dash.performed -= Dashing;
        actions.Player.GriffinStrike.performed -= UsingGriffinStrike;

        actions.Player.Attack.canceled -= Attacking;
        actions.Player.Move.canceled -= Movement;
        actions.Player.Jump.canceled -= Jumping;
    }
    
    void Start()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        if (box_col == null)
        {
            box_col = GetComponent<BoxCollider2D>();
        }

        speed = 8.0f;
        jump_force = 8.0f;
        ground_layer = LayerMask.GetMask("Ground", "OneWayPlatform");
        jump_multiplier = 0.5f;
        fall_multiplier = 1.0f;
        low_jump_multiplier = 1.0f;
        is_attacking = false;
        dashing_power = 10.0f;
        dashing_time = 0.2f;
        dashing_cooldown = 2.0f;
        can_dash = true;
        can_griffin_strike = true;
        can_move = true;
        griffin_strike_cooldown = 4.0f;
        if (rb != null)
        {
            default_gravity_scale = rb.gravityScale;
        }
        dash_trail = GetComponent<TrailRenderer>();


        checkpointPos = transform.position;
    }

    void Update()
    {
        if (is_dashing)
        {
            return;
        }

        if (!can_move)
        {
            move = 0f;
            animator.SetBool("IsRunning", false);
            return;
        }

        if (knockback.IsStunned())
        {
            animator.SetBool("IsRunning", false);
            return; 
        }
        
        if (PauseController.IsGamePaused)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsRunning", false);
            return;
        }

        is_grounded = Physics2D.OverlapCircle(ground_check_transform.position, ground_check_radius, ground_layer);
        animator.SetBool("IsJumping", !is_grounded);
        animator.SetFloat("YVelocity", rb.linearVelocity.y);
        rb.linearVelocityX = move * speed;
        
        ApplyBetterGravity();

        isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    void Movement(InputAction.CallbackContext ctx)
    {
        if (!can_move)
        {
            move = 0f;
            animator.SetBool("IsRunning", false);
            return;
        }
        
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

        if (audioSourceMove != null && moveAudio != null)
        {
            audioSourceMove.PlayOneShot(moveAudio);
        }
    }
    
    void Jumping(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && is_grounded)
        {
            rb.linearVelocityY = jump_force;
        } else if (ctx.canceled)
        {
            CutJump();
        }

        if (audioSourceJump != null && jumpAudio != null)
        {
            audioSourceJump.PlayOneShot(jumpAudio);
        }
    }

    void Attacking(InputAction.CallbackContext ctx)
    {
        bool isMenuOpen = menu != null && menu.is_menu_open;

        if (ctx.performed && combat != null && is_grounded && !is_attacking &&
            !PauseController.IsGamePaused && can_move && !isMenuOpen && !isPointerOverUI)
        {
            StartCoroutine(Attack());
        }

        if (audioSourceAttack != null && attackAudio != null)
        {
            audioSourceAttack.PlayOneShot(attackAudio);
        }
    }

    void Dashing(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && can_dash && is_grounded && !PauseController.IsGamePaused && can_move && !menu.is_menu_open)
        {
            if (!Skills.Instance.IsUnlocked(Skills.Skill.Dash))
            {
                return; 
            }
            StartCoroutine(Dash());
        }

        if (audioSourceDash != null && dashAudio != null)
        {
            audioSourceDash.PlayOneShot(dashAudio);
        }
    }

    void UsingGriffinStrike(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && !PauseController.IsGamePaused && can_move && is_grounded && !is_dashing && can_griffin_strike && !menu.is_menu_open)
        {
            if (!Skills.Instance.IsUnlocked(Skills.Skill.GriffinStrike))
            {
                return;
            }
            StartCoroutine(GriffinStrike());
        }

        if (audioSourceGS != null && gsAudio != null)
        {
            audioSourceGS.PlayOneShot(gsAudio);
        }
    }

    private void CutJump()
    {
        if (rb.linearVelocityY > 0.0f)
        {
            rb.linearVelocityY *= jump_multiplier;
        }
    }

    private void ApplyBetterGravity()
    {
        if (rb == null || actions == null)
        {
            return;
        }

        if (rb.gravityScale < 0.0f)
        {
            rb.gravityScale = default_gravity_scale * fall_multiplier;
        }
        else if (rb.gravityScale > 0.0f && actions.Player.Jump.IsPressed())
        {
            rb.gravityScale = default_gravity_scale * low_jump_multiplier;
        }
        else
        {
            rb.gravityScale = default_gravity_scale;
        }
    }
    
    public void Death()
    {
        animator.SetTrigger("Death");
        enabled = false;
        box_col.enabled = false;
        rb.simulated = false;
    }

    public void OnDeathAnimationFinished()
    {
        if (NarrativeManager.Instance.IsFinalCombat())
        {
            NarrativeManager.Instance.StartEnding(NarrativeManager.Endings.Defeat);
        }
        
    }
    
    private IEnumerator Attack()
    {
        is_attacking = true;
        can_move = false;
        animator.SetBool("IsAttacking", true);
        yield return new WaitForSeconds(0.1f);
        is_attacking = false;
        animator.SetBool("IsAttacking", false);
        can_move = true;
    }
    
    private IEnumerator Dash()
    {
        if (dash_cooldown_ui != null && !dash_cooldown_ui.cooldown_over)
        {
            yield break;
        }

        can_move = false;
        can_dash = false;
        is_dashing = true;
        
        dash_trail.Clear();
        dash_trail.emitting  = true;
        
        dash_cooldown_ui.StartCooldown(dashing_cooldown);
        
        float original_gravity =  rb.gravityScale;
        rb.gravityScale = 0;
        rb.linearVelocity = new Vector2(transform.localScale.x * dashing_power, 0.0f);
        
        float elapsed =  0.0f;
        while (elapsed < dashing_time)
        {
            combat.DashAttack(transform);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        rb.gravityScale = original_gravity;
        dash_trail.emitting  = false;
        is_dashing = false;
        yield return new WaitForSeconds(dashing_time);
        can_move =  true;
        yield return new WaitForSeconds(dashing_cooldown);
        can_dash = true;

    }

    private IEnumerator GriffinStrike()
    {
        if (strike_cooldown_ui != null && !strike_cooldown_ui.cooldown_over)
        {
            yield break;
        }
        
        can_griffin_strike = false;
        can_move = false;
        strike_cooldown_ui.StartCooldown(griffin_strike_cooldown);
        animator.SetBool("IsGriffinStriking", true);
        yield return new WaitForSeconds(1.1f);
        animator.SetBool("IsGriffinStriking", false);
        can_move = true;
        yield return new WaitForSeconds(griffin_strike_cooldown);
        can_griffin_strike = true;
    }
    
    void OnDrawGizmosSelected()
    {
        if (ground_check_transform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(ground_check_transform.position, ground_check_radius);
        }
        
    }

    public void TriggerRespawn(float duration = 0.5f)
    {
        if (!isRespawning)
        {
            StartCoroutine(Respawn(duration));
        }
    }

    private IEnumerator Respawn(float duration)
    {
        isRespawning = true;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        if (box_col != null)
        {
            box_col.enabled = false;
        }

        yield return new WaitForSeconds(duration);

        transform.position = checkpointPos;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = true;
        }
        if (box_col != null)
        {
            box_col.enabled = true;
        }

        if (playerHP != null)
        {
            Debug.Log("Resetting health after respawn");
            playerHP.ResetHealthAfterRespawn();
        }
        else
        {
            Debug.LogWarning("playerHP reference is missing on PlayerController!");
        }

        enabled = true;
        isRespawning = false;
    }



    #region Save and Load 
    public void Save(ref PlayerSaveData data)
    {
        data.Position = transform.position;
    }

    public void Load(PlayerSaveData data)
    {
        transform.position = data.Position;
    }
    #endregion
}

[System.Serializable]
public struct PlayerSaveData
{
    public Vector3 Position;
}