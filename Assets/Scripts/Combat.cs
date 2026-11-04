using System;
using UnityEngine;

public class Combat : MonoBehaviour
{
    public Transform attack_check_transform;
    private int attack_damage = 5;
    private float attack_range = 0.5f;
    private float attack_cooldown = 1.5f;
    private float next_attack_time;
    public LayerMask enemy_layer;
    public bool can_attack => Time.time >= next_attack_time;

    private void Start()
    {
        enemy_layer = LayerMask.GetMask("Enemy");
    }

    public void Attack()
    {
        if (!can_attack)
        {
            return;
        }
        
        Debug.Log("Attack!");
        next_attack_time = Time.time + attack_cooldown;
        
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

    private void OnDrawGizmosSelected()
    {
        if (attack_check_transform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attack_check_transform.position, attack_range);
        }
    }
    
}
