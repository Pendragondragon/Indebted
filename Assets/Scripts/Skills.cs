using System.Collections.Generic;

/*
 * Classe responsável pela gestão das habilidades desbloqueadas pelo jogador.
 * Permite desbloquear habilidades, verificar quais estão disponíveis e guardar ou
 * carregar o estado de cada habilidade.
 */
public class Skills
{
    // Lista das habilidades disponíveis.
    public enum Skill
    {
        Dash,
        GriffinStrike,
    }

    public static Skills Instance { get; } = new Skills();

    private List<Skill> unlocked_skills;

    //Inicializa a lista de habilidades desbloqueadas.
    public Skills()
    {
        unlocked_skills = new List<Skill>();
    }

    /*
     * Desbloqueia uma determinada habilidade.
     * Antes de a adicionar à lista, verifica se já está desbloqueada.
     */
    public void UnlockSkill(Skill skill)
    {
        if (!IsUnlocked(skill))
        {
            unlocked_skills.Add(skill);
        }
    }

    //Verifica se uma determinada habilidade já foi desbloqueada.
    public bool IsUnlocked(Skill skill)
    {
        return unlocked_skills.Contains(skill);
    }

    #region Save and Load
    //Guarda o estado das habilidades do jogador.
    public void Save(ref SkillsSaveData data)
    {
        data.DashUnlocked = IsUnlocked(Skill.Dash);
        data.GriffinStrikeUnlocked = IsUnlocked(Skill.GriffinStrike);
    }

    //Carrega o estado das habilidades do jogador.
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

//Estrutura responsável por armazenar o estado das habilidades do jogador
[System.Serializable]
public struct SkillsSaveData
{
    public bool DashUnlocked;
    public bool GriffinStrikeUnlocked;
}