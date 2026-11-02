using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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
   
   public Attributes base_attributes;
   public Attributes preview_attributes;
   
   public void Start()
   {
       starting_points = available_points;
       preview_attributes = base_attributes.Clone();

       foreach (AttributeSlot slot in slots)
       {
           slot.Setup(this);
       }
         
       RefreshUI();
   }

   public void RefreshUI()
   {
       points_text.text = available_points.ToString();

       foreach (AttributeSlot slot in slots)
       {
           slot.Refresh();
       }
       RefreshStatsMenu();
   }

   public int GetAttributeValue(AttributeType type, bool is_preview)
   {
       return is_preview ? preview_attributes.Get(type) : base_attributes.Get(type); 
   }

   public void ModifyAttributeValue(AttributeType type, int amount)
   {
       int current_preview =  preview_attributes.Get(type);

       if (amount > 0 && available_points <= 0)
       {
           return;
       }

       /*if (amount < 0 && current_preview <= 0)
       {
           return;
       }*/
       
       int permanent_base = base_attributes.Get(type);
       if (amount < 0 && current_preview <= permanent_base)
       {
           return;
       }
       
       preview_attributes.Set(type, current_preview +  amount);
       available_points -= amount;
       RefreshUI();
       
   }
   
   public void ConfirmChanges()
   {
      base_attributes = preview_attributes.Clone();
      starting_points = available_points;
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
       stats_slots[0].Refresh(Stats.max_health(base_attributes), Stats.max_health(preview_attributes));
       stats_slots[1].Refresh(Stats.attack_damage(base_attributes), Stats.attack_damage(preview_attributes));
       stats_slots[2].Refresh(Stats.attack_speed(base_attributes), Stats.attack_speed(preview_attributes));
   }
   
   
}
