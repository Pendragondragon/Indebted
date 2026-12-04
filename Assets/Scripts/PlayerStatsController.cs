using UnityEngine;

public class PlayerStatsController : MonoBehaviour
{
    public PlayerHP health;
    public Combat combat;

    private Attributes base_attributes => PlayerProgressionState.Instance.BaseAttributes;

    private void Start()
    {
        ApplyAllStats();
    }

    private void OnEnable()
    {
        PlayerProgressionState.Instance.Changed += ApplyAllStats;
        ApplyAllStats();
    }

    private void OnDisable()
    {
        PlayerProgressionState.Instance.Changed -= ApplyAllStats;
    }

    private void ApplyAllStats()
    {
        if (base_attributes == null)
        {
            return;
        }

        ApplyHealthStats();
        ApplyDamageStats();
    }

    private void ApplyHealthStats()
    {
        if (health != null)
        {
            health.SetMaxHealth(Stats.max_health(base_attributes));
        }
    }

    private void ApplyDamageStats()
    {
        if (combat != null)
        {
            combat.ApplyDamage(Stats.attack_damage(base_attributes), Stats.crit_chance(base_attributes));
        }
    }
}