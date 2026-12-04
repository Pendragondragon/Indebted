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
    public int available_points;
    private int starting_points;

    public Attributes base_attributes = new Attributes();
    public Attributes preview_attributes = new Attributes();

    private void Awake()
    {
        EnsureAttributesInitialized();
        starting_points = available_points;
    }

    public void Start()
    {
        EnsureAttributesInitialized();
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

    private void OnEnable()
    {
        EnsureAttributesInitialized();
        RefreshUI();
    }

    private void EnsureAttributesInitialized()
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
        EnsureAttributesInitialized();

        if (is_preview)
        {
            return preview_attributes.Get(type);
        }

        return base_attributes.Get(type);
    }

    public void ModifyAttributeValue(AttributeType type, int amount)
    {
        if (amount == 0)
        {
            return;
        }

        EnsureAttributesInitialized();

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

    public void ConfirmChanges()
    {
        EnsureAttributesInitialized();

        base_attributes = preview_attributes.Clone();
        starting_points = available_points;

        RefreshUI();
        on_stats_changed?.Invoke();
    }

    public void CancelChanges()
    {
        EnsureAttributesInitialized();

        preview_attributes = base_attributes.Clone();
        available_points = starting_points;
        RefreshUI();
    }

    public void RefreshStatsMenu()
    {
        if (stats_slots == null || stats_slots.Length < 3)
        {
            return;
        }

        EnsureAttributesInitialized();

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
        EnsureAttributesInitialized();

        preview_attributes = base_attributes.Clone();
        starting_points = available_points;
        RefreshUI();
        on_stats_changed?.Invoke();
    }

    public void SetAvailablePoints(int points)
    {
        EnsureAttributesInitialized();

        available_points = Mathf.Max(0, points);
        starting_points = available_points;
        preview_attributes = base_attributes.Clone();
        RefreshUI();
    }
}