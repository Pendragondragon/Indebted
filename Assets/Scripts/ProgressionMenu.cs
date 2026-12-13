using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * Classe responsável pela gestão do menu de atributos e estatísitcas do jogador.
 * Permite distribuir pontos pelos atributos, visualizar as alterações previstas nas estatísticas,
 * confirmar ou cancelar as alterações e atribuir pontos de bónus ao entrar em determinadas cenas.
 * Sincroniza os dados com o PlayerProgressionState, garantindo que os atributos e
 * os pontos disponíveis são partilhados entre cenas.
 */
public class ProgressionMenu : MonoBehaviour
{
    private const int NightSceneBonusPoints = 5;

    public event Action on_stats_changed;
    
    public TMP_Text points_text;
    public AttributeSlot[] slots;
    public StatSlot[] stats_slots;
    
    public int available_points;
    private int starting_points;
    
    public string[] five_point_scenes = new string[]
    {
        "Night2",
        "Night3",
        "Night 2",
        "Night 3",
        "SecondNight",
        "ThirdNight"
    };

    private string last_granted_scene = string.Empty;

    public Attributes base_attributes = new Attributes();
    public Attributes preview_attributes = new Attributes();

    private void Awake()
    {
        ApplyNightScenePointsIfNeeded();
        SyncFromSharedState();
    }

    public void Start()
    {
        ApplyNightScenePointsIfNeeded();
        SyncFromSharedState();
        EnsureSlotsSetup();
        RefreshUI();
    }

    private void OnEnable()
    {
        if (PlayerProgressionState.Instance != null)
        {
            PlayerProgressionState.Instance.Changed += HandleExternalStateChanged;
        }

        ApplyNightScenePointsIfNeeded();
        SyncFromSharedState();
        EnsureSlotsSetup();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (PlayerProgressionState.Instance != null)
        {
            PlayerProgressionState.Instance.Changed -= HandleExternalStateChanged;
        }
    }

    /*
     * Chamado quando o estado partilhado da progressão sofre alterações.
     * Atualiza os atributos e os pontos disponíveis com os novos valores, configura os elementos da interface
     * e atualiza a informação apresentada.
     */
    private void HandleExternalStateChanged()
    {
        SyncFromSharedState();
        EnsureSlotsSetup();
        RefreshUI();
    }
    
    // Configura os elementos da interface responsáveis pelos atributos.
    private void EnsureSlotsSetup()
    {
        if (slots == null) return;

        foreach (AttributeSlot slot in slots)
        {
            if (slot != null)
            {
                slot.Setup(this);
            }
        }
    }

    /*
     * Verifica se a cena atual corresponde à segunda ou terceira noite.
     * Caso corresponda e ainda não tenha recebido os pontos de bónus, atribui cinco pontos ao jogador.
     */
    private void ApplyNightScenePointsIfNeeded()
    {
        if (PlayerProgressionState.Instance == null) return;

        string sceneName = SceneManager.GetActiveScene().name;
        if (string.IsNullOrEmpty(sceneName) || sceneName == last_granted_scene)
        {
            return;
        }

        if (!IsSecondOrThirdNightScene(sceneName))
        {
            return;
        }

        last_granted_scene = sceneName;
        
        PlayerProgressionState.Instance.SetAvailablePoints(NightSceneBonusPoints);
    }

    /*
     * Verifica se o nome de uma cena corresponde à segunda ou terceira noite.
     * Primeiro compara o nome com os valores definidos no array five_point_scenes.
     * Caso não encontre correspondência, verifica também algumas variações
     * do nome através de comparações de texto.
     */
    private bool IsSecondOrThirdNightScene(string sceneName)
    {
        if (five_point_scenes != null)
        {
            foreach (string configuredName in five_point_scenes)
            {
                if (!string.IsNullOrWhiteSpace(configuredName) &&
                    string.Equals(sceneName, configuredName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        string lower = sceneName.ToLowerInvariant();
        return lower.Contains("night2") ||
               lower.Contains("night3");
    }

    /*
     * Obtém os atributos e os pontos disponíveis do jogador através do PlayerProgressionState e
     * atualiza os valores utilizados pelo menu.
     * Cria uma cópia dos atributos para permitir alterações temporárias antes de serem confirmadas.
     */
    private void SyncFromSharedState()
    {
        var state = PlayerProgressionState.Instance;
        if (state == null)
        {
            if (base_attributes == null) base_attributes = new Attributes();
            if (preview_attributes == null) preview_attributes = base_attributes.Clone();
            return;
        }

        base_attributes = state.BaseAttributes != null ? state.BaseAttributes.Clone() : new Attributes();
        available_points = state.AvailablePoints;
        starting_points = available_points;
        preview_attributes = base_attributes.Clone();
    }

    //Atualiza os elementos do menu.
    public void RefreshUI()
    {
        if (points_text != null)
        {
            points_text.text = available_points.ToString();
        }

        if (slots != null)
        {
            foreach (AttributeSlot slot in slots)
            {
                if (slot != null)
                {
                    slot.Refresh();
                }
            }
        }

        RefreshStatsMenu();
    }

    //Devolve o valor de um determinado atributo (permanente ou temporário).
    public int GetAttributeValue(AttributeType type, bool is_preview)
    {
        if (is_preview && preview_attributes != null)
        {
            return preview_attributes.Get(type);
        }

        return base_attributes != null ? base_attributes.Get(type) : 0;
    }

    /*
     * Altera temporariamente o valor de um atributo.
     * Quando recebe um valor positivo, aumenta o atributo.
     * Quando recebe um valor negativo, remove pontos anteriormente distribuídos,
     * sem permitir que o atributo fique abaixo do seu valor permanente.
     * No final, atualiza a interface.
     */
    public void ModifyAttributeValue(AttributeType type, int amount)
    {
        if (amount == 0)
        {
            return;
        }

        if (base_attributes == null)
        {
            base_attributes = new Attributes();
        }
        if (preview_attributes == null)
        {
            preview_attributes = base_attributes.Clone();
        }

        int current_preview = preview_attributes.Get(type);
        int permanent_base = base_attributes.Get(type);

        if (amount > 0)
        {
            if (available_points <= 0)
            {
                return;
            }

            int applied = Mathf.Min(amount, available_points);
            preview_attributes.Set(type, current_preview + applied);
            available_points -= applied;
        }
        else
        {
            int removable = current_preview - permanent_base;
            if (removable <= 0)
            {
                return;
            }

            int removed = Mathf.Min(-amount, removable);
            preview_attributes.Set(type, current_preview - removed);
            available_points += removed;
        }
        

        RefreshUI();
    }

    /*
     * Confirma as alterações feitas aos atributos.
     * Copia os valores temporários para os atributos permanentes, atualiza os pontos disponíveis,
     * atualiza a interface e notifica os restantes através do evento.
     */
    public void ConfirmChanges()
    {
        if (preview_attributes == null)
        {
            preview_attributes = base_attributes != null ? base_attributes.Clone() : new Attributes();
        }

        base_attributes = preview_attributes.Clone();
        starting_points = available_points;

        if (PlayerProgressionState.Instance != null)
        {
            PlayerProgressionState.Instance.Commit(base_attributes, available_points);
        }

        RefreshUI();
        on_stats_changed?.Invoke();
    }

    /*
     * Cancela as alterações feitas aos atributos.
     * Restaura os valores temporários para os valores permanentes, devolve
     * a quantidade inicial de pontos disponíveis e atualiza a interface.
     */
    public void CancelChanges()
    {
        if (base_attributes == null)
        {
            base_attributes = new Attributes();
        }

        preview_attributes = base_attributes.Clone();
        available_points = starting_points;
        RefreshUI();
    }

    /*
     * Atualiza as estatísticas apresentadas no menu de progressão.
     * Compara os valores calculados a partir dos atributos permanentes com
     * os valores previstos, permitindo visualizar as alterações na vida máxima,
     * dano de ataque e chance de crítico.
     */
    public void RefreshStatsMenu()
    {
        if (stats_slots == null || stats_slots.Length < 3 || base_attributes == null || preview_attributes == null)
        {
            return;
        }

        if (stats_slots[0] != null)
        {
            stats_slots[0].Refresh(Stats.max_health(base_attributes), Stats.max_health(preview_attributes));
        }
        if (stats_slots[1] != null)
        {
            stats_slots[1].Refresh(Stats.attack_damage(base_attributes), Stats.attack_damage(preview_attributes));
        }
        if (stats_slots[2] != null)
        {
            stats_slots[2].Refresh(Stats.crit_chance(base_attributes), Stats.crit_chance(preview_attributes));
        }
    }

    //Sincroniza os atributos temporários com os atributos permanentes.
    public void SyncPreviewFromBase()
    {
        if (base_attributes == null)
        {
            base_attributes = new Attributes();
        }

        preview_attributes = base_attributes.Clone();
        starting_points = available_points;
        RefreshUI();
        on_stats_changed?.Invoke();
    }

    
    //Define a quantidade de pontos disponíveis para o jogador.
    public void SetAvailablePoints(int points)
    {
        if (PlayerProgressionState.Instance != null)
        {
            PlayerProgressionState.Instance.SetAvailablePoints(points);
        }
    }
}