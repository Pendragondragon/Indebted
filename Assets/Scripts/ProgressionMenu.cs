using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ProgressionMenu : MonoBehaviour
{
    private const int NightSceneBonusPoints = 5;

    public event Action on_stats_changed;

    [Header("UI References")]
    public TMP_Text points_text;
    public AttributeSlot[] slots;
    public StatSlot[] stats_slots;

    [Header("Settings")]
    public int available_points;
    private int starting_points;

    [Tooltip("Scene names that grant 5 attribute points. Leave as-is or match your exact Night 2 / Night 3 scene names.")]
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

    private void HandleExternalStateChanged()
    {
        SyncFromSharedState();
        EnsureSlotsSetup();
        RefreshUI();
    }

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

        // Sets the player to 5 points on the 2nd/3rd night scene; change to AddPoints(NightSceneBonusPoints) if they should stack.
        PlayerProgressionState.Instance.SetAvailablePoints(NightSceneBonusPoints);
    }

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
               lower.Contains("night 2") ||
               lower.Contains("secondnight") ||
               lower.Contains("night3") ||
               lower.Contains("night 3") ||
               lower.Contains("thirdnight");
    }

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

    public int GetAttributeValue(AttributeType type, bool is_preview)
    {
        if (is_preview && preview_attributes != null)
        {
            return preview_attributes.Get(type);
        }

        return base_attributes != null ? base_attributes.Get(type) : 0;
    }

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

        int updatedPreview = preview_attributes.Get(type);
        Debug.Log($"[ProgressionMenu] Modify {type} by {amount} | avail={available_points}, preview={updatedPreview}, base={permanent_base}");

        RefreshUI();
    }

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

    public void SetAvailablePoints(int points)
    {
        if (PlayerProgressionState.Instance != null)
        {
            PlayerProgressionState.Instance.SetAvailablePoints(points);
        }
    }
}