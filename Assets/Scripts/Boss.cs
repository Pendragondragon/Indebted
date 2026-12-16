using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * Classe responsável pelo comportamento do Boss.
 * Controla a perseguição, os ataques, o Dash, o dano que recebe e a morte do Boss, a animação,
 * os sons e a interface da barra de vida.
 */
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
    
    [SerializeField] private int max_health = 100;
    private float health;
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
        
        health = max_health;
        health_panel.SetActive(false);
        
        can_dash = true;
        dashing_power = 30.0f;
        dashing_time = 0.2f;
        dashing_cooldown = 5.0f;
        dash_min_distance = 1.0f;
        dash_max_distance = 5.0f;
        ply_layer = LayerMask.GetMask("Player");
        
    }
    
    /* 
     * Controla o comportamento e o movimento do Boss.
     * Verifica se o combate está ativo.
     * Determina se deve executar o Dash, perseguir o jogador ou iniciar um ataque.
     */
    private void FixedUpdate()
    {
        if (!fight_started || is_dead || knockback.IsStunned() || is_dashing)
        {
            return;
        }

        if (player_health.GetHealth() <= 0)
        {
            health = max_health;
            UpdateHealthUI();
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
    
    /*
     * Inverte a direção do Boss.
     * Impede a alteração da direção durante um ataque.
     */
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
    
    /*
     * Se o Boss não estiver a atacar e o tempo de cooldown do ataque tiver terminado,
     * inicia a coroutine responsável pelo ataque.
     */
    void Attacking()
    { 
       if(!is_attacking && can_attack && PlayerInRange())
       {
           StartCoroutine(AttackPlayer());
       }
    }
    
    /*
     * Processa o dano recebido pelo Boss.
     * Aplica o knockback e o hit flash, atualiza os pontos de vida e reproduz o respetivo som.
     */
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

    /*
     * Atualiza os pontos de vida do Boss.
     * Limita a vida entre zero e o valor máximo, atualiza a interface e
     * inicia a morte do boss quando a vida chega a zero.
     */
    public void SetHealth(float healthChange)
    {
        health += healthChange;
        health = Mathf.Clamp(health, 0, max_health);
        UpdateHealthUI();

        if (health <= 0)
        {
            Die();
        }
    }

    //Atualiza os elementos da interface relativos à vida do Boss.
    private void UpdateHealthUI()
    {
        health_slider.maxValue = max_health;
        health_slider.value = health;
        health_text.text = health + "/" + max_health;
    }
    
    /*
     * Ativa a animação de morte, impede novas ações, desativa as colisões
     * e a física do boss e esconde a interface de vida.
     */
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

    /*
     * Chamado quando a animação de morte termina.
     * Notifica o NarrativeManager de que o combate foi concluído.
     */
    public void DeathAnimationFinished()
    {
        NarrativeManager.Instance.CombatCompleted();
    }
    
    /*
     * Controla a perseguição.
     * Determina a direção em que o Boss deve mover-se e verifica se o jogador está
     * ao alcance de ataque para interromper o movimento.
     * Durante um ataque, mantém o Boss parado.
     */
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

    /*
     * Inicia o combate com o jogador.
     * Apresenta a barra de vida, atualiza os seus valores e inicia a animação de movimento.
     */
    private void StartFight()
    {
        fight_started = true;
        health_panel.SetActive(true);
        UpdateHealthUI();
        animator.SetBool("Walk", true);
    }
    
    /*
     * Deteta a entrada do jogador na arena do Boss.
     * Guarda a referência do jogador e inicia o combate caso este ainda não tenha inicado
     * e o Boss não esteja morto.
     */
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !fight_started && !is_dead)
        {
            player = other.transform;
            StartFight();
        }
    }

    /*
     * Aplica dano ao jogador durante o ataque.
     * Verifica se o Boss ainda está vivo e se o jogador se encontra dentro
     * da área de ataque antes de aplicar o dano.
     */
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

    /*
     * Verifica se existe um jogador dentro do alcance de ataque.
     * Devolve verdadeiro caso encontre um objeto com a tag Player.
     */
    private bool PlayerInRange()
    {
       Collider2D hit = Physics2D.OverlapCircle(attack_transform.position, attack_range, ply_layer);

       if (hit == null)
       {
           return false;
       }

       return hit.CompareTag("Player");
    }
    
    /*
     * Executa a sequência de ataque.
     * Impede a realização de outros ataques, interrompe o movimento, ativa a animação de ataque e
     * reproduz o respetivo som.
     * Após o tempo definido para o ataque, termina a animação e permite
     * outro ataque após o período de cooldown.
     */
    private IEnumerator AttackPlayer()
    {
        is_attacking = true;
        can_attack = false; ;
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

    /*
     * Executa a habilidade de Dash.
     * Desativa temporariamente a possibilidade de utilizar outro Dash e aplica uma velocidade no eixo x.
     * Durante a execução, aplica dano ao jogador se o detetar.
     * Permite um novo Dash após o cooldown.
     */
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

    /*
     * Chamado quando termina a animação de morte(Badu).
     * Inicia um dos finais através do NarrativeManager.
     */
    public void OnBaduDeathAnimation()
    {
        NarrativeManager.Instance.StartEnding(NarrativeManager.Endings.Victory);
    }
    
}
