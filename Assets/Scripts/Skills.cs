using System.Collections.Generic;
using UnityEngine;

public class Skills
{
   public enum Skill
   {
      Dash,
      GriffinStrike,
   }

   public static Skills Instance { get; } = new Skills();
   
   private List<Skill> unlocked_skills;
   
   public Skills()
   {
      unlocked_skills = new List<Skill>();
   }
   
   public void UnlockSkill(Skill skill)
   {
      if (!IsUnlocked(skill))
      {
         unlocked_skills.Add(skill);  
      }
   }

   public bool IsUnlocked(Skill skill)
   {
      return unlocked_skills.Contains(skill);
   }
   
}
