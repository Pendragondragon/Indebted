using UnityEngine;

/*
 * Classe responsável por aplicar os atributos do jogador às respetivas estatísticas.
 * Obtém os atributos base e utiliza-os para calcular a vida máxima, o dano de ataque e a chance de crítico.
 * Atualiza automaticamente estas estatísticas sempre que os atributos do jogador são modificados.
 */
public class PlayerStatsController : MonoBehaviour
{
    public PlayerHP health;
    public Combat combat;

    // Obtém os atributos base do jogador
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

    //Atualiza todas as estatísticas do jogador.
    private void ApplyAllStats()
    {
        if (base_attributes == null)
        {
            return;
        }

        ApplyHealthStats();
        ApplyDamageStats();
    }

    //Atualiza a vida máxima do jogador.
    private void ApplyHealthStats()
    {
        if (health != null)
        {
            health.SetMaxHealth(Stats.max_health(base_attributes));
        }
    }

    //Atualiza o dano de ataque e chance de critíco do jogador.
    private void ApplyDamageStats()
    {
        if (combat != null)
        {
            combat.ApplyDamage(Stats.attack_damage(base_attributes), Stats.crit_chance(base_attributes));
        }
    }
}