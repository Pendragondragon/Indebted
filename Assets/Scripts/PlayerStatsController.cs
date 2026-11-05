using System;
using UnityEngine;

public class PlayerStatsController : MonoBehaviour
{
    [Header("References to Player Components")]
    public ProgressionMenu  progression_menu;
    
    public PlayerHP health;
    public Combat combat;
    
    private Attributes base_attributes => progression_menu.base_attributes;
    
    void Start()
    {
        ApplyAllStats();
    }

    private void OnEnable()
    {
        progression_menu.on_stats_changed += ApplyAllStats;
    }

    private void OnDisable()
    {
        progression_menu.on_stats_changed -= ApplyAllStats;
    }
    
    private void ApplyAllStats()
    {
        ApplyHealthStats();
        ApplyDamageStats();
    }

    private void ApplyHealthStats()
    {
        health.SetMaxHealth(Stats.max_health(base_attributes));
    }

    private void ApplyDamageStats()
    {
        combat.ApplyDamage(Stats.attack_damage(base_attributes), Stats.crit_chance(base_attributes));
    }
    
}
