using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;

/*
 * Classe responsável pelo comportamento dos inimigos.
 * Controla a movimentação, patrulha, deteção e perseguição do jogador, ataques, receção de dano e morte.
 * Também gere as animações, os efeitos visuais de dano, o knockback, os sons e a barra de vida do inimigo.
 */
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
        if (player_health.GetHealth() <= 0)
        {
            Health = MaxHealth;
        }
        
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
    
    //Inverte a direção para a qual o inimigo está virado.
    void Flip()
    {
        moving_right = !moving_right;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    /*
     * Controla a patrulha do inimigo.
     * Utiliza Raycasts para verificar se existe chão e se há paredes ou obstáculos à frente.
     * Caso não exista chão ou seja detetado um obstáculo, inverte a direção
     * ou para de perseguir o jogador e inverte a direção.
     */
    private void Patrol()
    {
        animator.SetBool("Walking", true);
        rb.linearVelocity = new Vector2((moving_right ? 1 : -1) * speed, rb.linearVelocity.y);
        Vector2 direction = moving_right ? Vector2.right : Vector2.left;
        RaycastHit2D ground_info = Physics2D.Raycast(ground_check_transform.position, Vector2.down, 1.0f, ground_check_layer);
        RaycastHit2D wall_info = Physics2D.Raycast(wall_check_transform.position, direction, 0.2f, wall_check_layer);
        
        if (ground_info.collider == false ||  wall_info.collider == true)
        {
            player_found = false;
            taken_damage = false;
            Flip();
        }
        
    }
    
    /*
     * Verifica se o jogador está dentro da área de deteção do inimigo.
     * Caso o jogador seja encontrado, ativa o estado de perseguição e calcula a distância em x entre ambos.
     * Se o jogador estiver dentro do alcance de ataque e o inimigo puder atacar.
     */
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
    
    /*
     * Executado quando o inimigo recebe dano.
     * Cancela o ataque atual, ativa o efeito visual de dano,
     * aplica knockback, indica que o inimigo foi atingido, atualiza a vida
     * e reproduz o respetivo som de dano.
     */
    public void TakeDamage(float damageAmount, Vector2 attacker_position)
    {
        CancelAttack();
        hit_flash.OnDamage();
        knockback.ApplyKnockback(attacker_position, 1.0f, 2.0f,0.6f);
        taken_damage = true;
        SetHealth(-damageAmount);
        
        if (audioSourceHurtE != null && hurtEAudio != null)
        {
            audioSourceHurtE.PlayOneShot(hurtEAudio);
        }
    }

    //Altera a quantidade de vida do inimigo.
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

    //Trata da morte do inimigo.
    void Die()
    {
        animator.SetTrigger("Death");
        if (rb != null)
        {
            rb.simulated = false;
        }
      
        BoxCollider2D boxCol = GetComponent<BoxCollider2D>();
        if (boxCol != null)
        {
            boxCol.enabled = false;
        }
        
        enabled = false;
    }

    // Destrói o objeto do inimigo após um intervalo.
    public void OnDeathFinished()
    {
        Destroy(gameObject, 2.5f); 
    }
    
    /*
     * Controla a perseguição do jogador.
     * Calcula a posição horizontal do jogador em relação ao inimigo  e altera a
     * direção do inimigo caso seja necessário.
     * Se o jogador estiver dentro do alcance de ataque ou o inimigo já estiver a atacar,
     * interrompe a movimentação horizontal.
     * Quando a distância entre ambos ultrapassa um certo valor, para de perseguir.
     */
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

    //Aplica dano ao jogador.
    public void DamageToPlayer()
    {
        player_health.TakeDamage(attack_damage, transform.position);
    }

    //Cancela o ataque atual.
    private void CancelAttack()
    {
        StopCoroutine(AttackPlayer());
        is_attacking = false;
        can_attack = true;
        animator.SetBool("Attacking", false);

    }

    /*
     * Controla a execução do ataque do inimigo.
     * Ativa o estado de ataque e impede o início de outros ataques.
     * Reproduz o som correspondente e mantém a animação de ataque ativa durante 0,5 segundos.
     * Depois desse período, termina o ataque e inicia um cooldown antes de permitir um novo ataque.
     */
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