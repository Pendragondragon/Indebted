using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/*
 * Classe responsável pela gestão da árvore de habilidades do jogador.
 * Permite desbloquear habilidades.
 * Atualiza os ícones das habilidades para indicar quais já foram desbloqueadas.
 */
public class SkillsTree : MonoBehaviour
{
    [SerializeField] private ProgressionMenu progression_menu;
    [SerializeField] private TMP_Text points_text;
    [SerializeField] private Image dash_icon;
    [SerializeField] private Image griffin_icon;

    /*
     * Obtém os atributos temporários do jogador.
     * Permite verificar os requisitos das habilidades antes de as desbloquear.
     */
    private Attributes preview_attributes => progression_menu.preview_attributes;

    /*
     * Desbloqueia a habilidade Dash.
     * Verifica se a habilidade ainda não foi desbloqueada, se o jogador possui pelo menos 14 pontos de
     * dexterity e se tem pontos disponíveis.
     */
    public void DashSkill()
    {
        if (!Skills.Instance.IsUnlocked(Skills.Skill.Dash) && preview_attributes.dexterity >= 14 && progression_menu.available_points > 0)
        {
            Debug.Log("Unlocked");
            progression_menu.available_points--;
            Skills.Instance.UnlockSkill(Skills.Skill.Dash);
            dash_icon.gameObject.SetActive(true);
            RefreshPoints();
            progression_menu.RefreshUI();
        }
    }

    /*
     * Desbloqueia a habilidade Griffin Strike.
     * Verifica se a habilidade ainda não foi desbloqueada, se o jogador possui pelo menos 13 pontos de strength
     * e se tem pontos disponíveis.
     */
    public void GriffinStrikeSkill()
    {
        if (!Skills.Instance.IsUnlocked(Skills.Skill.GriffinStrike) && preview_attributes.strength >= 13 && progression_menu.available_points > 0)
        {
            progression_menu.available_points--;
            Skills.Instance.UnlockSkill(Skills.Skill.GriffinStrike);
            griffin_icon.gameObject.SetActive(true);
            RefreshPoints();
            progression_menu.RefreshUI();
        }
    }

    //Atualiza o texto que apresenta a quantidade de pontos disponíveis.
    public void RefreshPoints()
    {
        points_text.text = progression_menu.available_points.ToString();
    }

    /*
     * Atualiza os elementos da árvore de habilidades.
     * Verifica quais habilidades estão desbloqueadas e ativa ou desativa
     * os respetivos ícones.
     */
    public void RefreshUI()
    {
        if (dash_icon != null)
        {
            dash_icon.gameObject.SetActive(Skills.Instance.IsUnlocked(Skills.Skill.Dash));
        }

        if (griffin_icon != null)
        {
            griffin_icon.gameObject.SetActive(Skills.Instance.IsUnlocked(Skills.Skill.GriffinStrike));
        }

        RefreshPoints();
    }

    private void OnEnable()
    {
        RefreshUI();
    }
}