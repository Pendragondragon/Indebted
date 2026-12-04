using System.Collections.Generic;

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

    #region Save and Load
    public void Save(ref SkillsSaveData data)
    {
        data.DashUnlocked = IsUnlocked(Skill.Dash);
        data.GriffinStrikeUnlocked = IsUnlocked(Skill.GriffinStrike);
    }

    public void Load(SkillsSaveData data)
    {
        unlocked_skills.Clear();

        if (data.DashUnlocked)
        {
            UnlockSkill(Skill.Dash);
        }

        if (data.GriffinStrikeUnlocked)
        {
            UnlockSkill(Skill.GriffinStrike);
        }
    }
    #endregion
}

[System.Serializable]
public struct SkillsSaveData
{
    public bool DashUnlocked;
    public bool GriffinStrikeUnlocked;
}