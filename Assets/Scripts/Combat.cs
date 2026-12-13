using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/*
 * Classe responsável pela gestão do sistema de combate do jogador.
 * Gere os ataques normais, o dano crítico, o dano provocado pelo Dash e o Griffin Strike. 
 */
public class Combat : MonoBehaviour
{
    public Transform attack_check_transform;
    private int attack_damage;
    private float crit_chance;
    private float crit_multiplier = 1.5f;
    private float attack_range = 0.5f;
    public LayerMask enemy_layer;

    public GameObject damage_popup;
    
    private int dash_damage;
    private int hits_applied;
    
    private void Start()
    {
        enemy_layer = LayerMask.GetMask("Enemy");
        dash_damage = Mathf.RoundToInt(attack_damage * 1.5f);
        hits_applied = 0;
    }

    /*
     * Executa o ataque normal do jogador.
     * Deteta todos os inimigos dentro do alcance de ataque.
     * Calcula o dano a aplicar, tendo em conta a possibilidade de um golpe crítico, e aplica
     * o dano ao inimigo.
     * Ativa o HitStop e apresenta um indicador com o valor de dano causado.
     */
    public void Attack()
    {
        
        if (attack_check_transform != null)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attack_check_transform.position, attack_range, enemy_layer);

            foreach (Collider2D enemy_collider in hitEnemies)
            {
                Enemy enemyScript = enemy_collider.GetComponent<Enemy>();
                Boss boss = enemy_collider.GetComponent<Boss>();
                if (enemyScript != null || boss != null)
                {
                    int real_damage = attack_damage;
                    if (Random.value < crit_chance)
                    {
                        real_damage = Mathf.RoundToInt(real_damage * crit_multiplier);
                    }

                    if (boss != null)
                    {
                        boss.TakeDamage(real_damage, transform.position);
                    }
                    else
                    {
                        enemyScript.TakeDamage(real_damage, transform.position);    
                    }
                    
                    HitStop.Instance.Stop(0.08f);
                    
                    if (damage_popup != null)
                    {
                        var popup = Instantiate(damage_popup, transform.position,Quaternion.identity);
                        popup.GetComponent<PopUp>().Setup(real_damage);
                    }
                }
                
            }
        }
    }
    
    /*
     * Executa a habilidade Dash.
     * Deteta os inimigos dentro do alcance de ataque e aplica o dano.
     * Controla o número de impactos aplicados, ativa o HitStop no primeiro impacto e apresenta um indicador
     * com o valor de dano causado.
     */
    public void DashAttack(Transform player)
    {
        Collider2D[] hit_enemies = Physics2D.OverlapCircleAll(player.position, 0.8f, enemy_layer);
        
        foreach (Collider2D enemy_collider in hit_enemies)
        {
            Enemy enemyScript = enemy_collider.GetComponent<Enemy>();
            Boss boss = enemy_collider.GetComponent<Boss>();
            if (enemyScript != null || boss != null)
            {
                if (hits_applied >= 2)
                {
                    break;
                }
                
                if (boss != null)
                {
                    boss.TakeDamage(dash_damage, transform.position);
                }
                else
                {
                    enemyScript.TakeDamage(dash_damage, transform.position);
                    
                }
                Debug.Log(dash_damage);
                hits_applied++;
                HitStop.Instance.Stop(0.08f);   
                

                if (damage_popup != null)
                {
                    var popup = Instantiate(damage_popup, transform.position, Quaternion.identity);
                    popup.GetComponent<PopUp>().Setup(dash_damage);
                }
            }
            
        }
    }

    /*
     * Executa a habilidade Griffin Strike.
     * Deteta os inimigos dentro do alcance de ataque e aplica o dano. 
     * Verifica a possibilidade de um golpe crítico e aplica o dano ao inimigo ou Boss detetado.
     * Ativa o HitStop e apresenta o valor de dano através de um indicador.
     */
    public void GriffinStrikeAttack()
    {
        if (attack_check_transform != null)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attack_check_transform.position, attack_range, enemy_layer);

            foreach (Collider2D enemy_collider in hitEnemies)
            {
                Enemy enemyScript = enemy_collider.GetComponent<Enemy>();
                Boss boss = enemy_collider.GetComponent<Boss>();
                if (enemyScript != null || boss != null)
                {
                    int real_damage = Mathf.RoundToInt(attack_damage * 2.25f);
                    if (Random.value < crit_chance)
                    {
                        real_damage = Mathf.RoundToInt(real_damage * crit_multiplier);
                    }

                    if (boss != null)
                    {
                        boss.TakeDamage(real_damage, transform.position);
                    }
                    else
                    {
                        enemyScript.TakeDamage(real_damage, transform.position);   
                    }
                    HitStop.Instance.Stop(0.1f);
                    
                    if (damage_popup != null)
                    {
                        var popup = Instantiate(damage_popup, transform.position,Quaternion.identity);
                        popup.GetComponent<PopUp>().Setup(real_damage);
                    }
                }
                
            }
        } 
    }

    //Recebe e atualiza os valores de dano e probabilidade de ataque crítico do jogador.
    public void ApplyDamage(int dmg, float crit_ch)
    {
        this.attack_damage = dmg;
        this.crit_chance = crit_ch;
    }
    
    //Reinicia o contador de impactos da habilidade Dash.
    public void ResetDashHits()
    {
        hits_applied = 0;
    }
    
    private void OnDrawGizmosSelected()
    {
        if (attack_check_transform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attack_check_transform.position, attack_range);
        }
    }
    
}
