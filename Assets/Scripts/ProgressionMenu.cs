using System;
using TMPro;
using UnityEngine;

public class ProgressionMenu : MonoBehaviour
{
    public event Action on_stats_changed;

    [Header("UI References")]
    public TMP_Text points_text;
    public AttributeSlot[] slots;
    public StatSlot[] stats_slots;

    [Header("Settings")]
    public int available_points = 5;
    private int starting_points;

    public Attributes base_attributes = new Attributes();
    public Attributes preview_attributes = new Attributes();

    private void Awake()
    {
        if (base_attributes == null)
        {
            base_attributes = new Attributes();
        }
        if (preview_attributes == null)
        {
            preview_attributes = base_attributes.Clone();
        }
    }

    public void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasPersistentPoints)
        {
            base_attributes = GameManager.Instance.PersistentAttributes.Clone();
            preview_attributes = base_attributes.Clone();
            available_points = GameManager.Instance.PersistentAvailablePoints;
        }
        else
        {
            if (base_attributes == null)
            {
                base_attributes = new Attributes();
            }
            if (preview_attributes == null)
            {
                preview_attributes = base_attributes.Clone();
            }
        }

        starting_points = available_points;

        if (slots != null)
        {
            foreach (AttributeSlot slot in slots)
            {
                if (slot != null)
                {
                    slot.Setup(this);
                }
            }
        }

        RefreshUI();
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
        int current_preview = preview_attributes.Get(type);

        if (amount > 0 && available_points <= 0)
        {
            return;
        }

        int permanent_base = base_attributes.Get(type);
        if (amount < 0 && current_preview <= permanent_base)
        {
            return;
        }

        preview_attributes.Set(type, current_preview + amount);
        available_points -= amount;
        RefreshUI();
    }

    public void ConfirmChanges()
    {
        base_attributes = preview_attributes.Clone();
        starting_points = available_points;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CommitFromMenu(base_attributes, available_points);
        }

        RefreshUI();
        on_stats_changed?.Invoke();
    }

    public void CancelChanges()
    {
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

    public void SetPointsFromPersistent(int points)
    {
        available_points = points;
        starting_points = points;
        preview_attributes = base_attributes.Clone();
        RefreshUI();
    }

    private void OnEnable()
    {
        if (preview_attributes == null && base_attributes != null)
        {
            preview_attributes = base_attributes.Clone();
        }

        RefreshUI();
    }

    
}