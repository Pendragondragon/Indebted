using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;


public class Combat : MonoBehaviour
{
    public Transform attack_check_transform;
    private int attack_damage;
    private float crit_chance;
    private float crit_multiplier = 1.5f;
    private float attack_range = 0.5f;
    private float attack_cooldown = 0.5f;
    private float next_attack_time;
    public LayerMask enemy_layer;
    public bool can_attack => Time.time >= next_attack_time;

    public GameObject damage_popup;
    
    private int dash_damage;
    
    private void Start()
    {
        enemy_layer = LayerMask.GetMask("Enemy");
        dash_damage = Mathf.RoundToInt(attack_damage * 1.5f);
    }

    public void Attack()
    {
        if (!can_attack)
        {
            return;
        }
        
        next_attack_time = Time.time + attack_cooldown;
        
        if (attack_check_transform != null)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attack_check_transform.position, attack_range, enemy_layer);

            foreach (Collider2D enemy_collider in hitEnemies)
            {
                Enemy enemyScript = enemy_collider.GetComponent<Enemy>();
                MiniBoss boss = enemy_collider.GetComponent<MiniBoss>();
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

    public void DashAttack(Transform player)
    {
        Collider2D[] hit_enemies = Physics2D.OverlapCircleAll(player.position, 0.8f, enemy_layer);

        foreach (Collider2D enemy_collider in hit_enemies)
        {
            Enemy enemyScript = enemy_collider.GetComponent<Enemy>();
            MiniBoss boss = enemy_collider.GetComponent<MiniBoss>();
            if (enemyScript != null || boss != null)
            {
                if (boss != null)
                {
                    boss.TakeDamage(dash_damage, transform.position);
                }
                else
                {
                    enemyScript.TakeDamage(dash_damage, transform.position);   
                }
                HitStop.Instance.Stop(0.1f);

                if (damage_popup != null)
                {
                    var popup = Instantiate(damage_popup, transform.position, Quaternion.identity);
                    popup.GetComponent<PopUp>().Setup(dash_damage);
                }
            }
            
        }
    }

    public void GriffinStrikeAttack()
    {
        if (attack_check_transform != null)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attack_check_transform.position, attack_range, enemy_layer);

            foreach (Collider2D enemy_collider in hitEnemies)
            {
                Enemy enemyScript = enemy_collider.GetComponent<Enemy>();
                MiniBoss boss = enemy_collider.GetComponent<MiniBoss>();
                if (enemyScript != null || boss != null)
                {
                    int real_damage = Mathf.RoundToInt(attack_damage * 4.25f);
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

    public void ApplyDamage(int dmg, float crit_ch)
    {
        this.attack_damage = dmg;
        this.crit_chance = crit_ch;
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
