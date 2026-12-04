using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NarrativeManager : MonoBehaviour
{
    private enum Story
    {
        Day1TaxCollector,
        Day1Badu,
        Night1Badu,
        Night1Combat,
        Night1Ending,

        Day2TaxCollector,
        Day2Badu,
        Day2BaduPart2,
        Night2,
        Night2Combat,
        Night2Ending,

        Day3TaxCollector,
        Day3BaduTavern,
        Night3,
        Night3Combat,
        Night3Final,
        Night3BaduCombat
    }

    public enum Endings
    {
        Pacifist,
        Victory,
        Defeat
    }

    public static NarrativeManager Instance;
    private Story current_story;
    private Endings current_ending;
    
    [SerializeField] private int points_per_night_scene = 5;

    [SerializeField] private NPCDialogue day1_tax_collector;
    [SerializeField] private NPCDialogue day1_badu;
    [SerializeField] private NPCDialogue night1_badu;
    [SerializeField] private NPCDialogue night1_ending;

    [SerializeField] private NPCDialogue day2_tax_collector;
    [SerializeField] private NPCDialogue day2_badu;
    [SerializeField] private NPCDialogue day2_badu_part2;
    [SerializeField] private NPCDialogue night2;
    [SerializeField] private NPCDialogue night2_ending;

    [SerializeField] private NPCDialogue day3_tax_collector;
    [SerializeField] private NPCDialogue day3_badu;
    [SerializeField] private NPCDialogue night3;
    [SerializeField] private NPCDialogue night3_final;

    private string dialogue_scene;
    private string night1_scene;
    private string night2_scene;
    private string night3_scene;
    private string badu_combat;
    private string ending_scene;

    private Npc dialogue_runner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        current_story = Story.Day1TaxCollector;
        dialogue_scene = "DialogueScene";
        night1_scene = "Night1";
        night2_scene = "Night2";
        night3_scene = "Night3";
        badu_combat = "FinalBoss";
        ending_scene = "EndingScene";
    }

    private void LoadSceneWithPoints(string sceneName, int bonusPoints)
    {
        if (GameManager.Instance != null && bonusPoints > 0)
        {
            GameManager.Instance.AwardScenePoints(bonusPoints);
        }

        TransitionController.Instance.LoadWithCircleWipe(sceneName);
    }

    private void StartDialogue(NPCDialogue dialogue)
    {
        Time.timeScale = 1f;
        dialogue_runner.Dialogue(dialogue);
    }

    public void RegisterDialogue(Npc npc)
    {
        dialogue_runner = npc;
        StartCurrentPart();
    }

    private void StartCurrentPart()
    {
        switch (current_story)
        {
            case Story.Day1TaxCollector:
                StartDialogue(day1_tax_collector);
                break;
            case Story.Day1Badu:
                StartDialogue(day1_badu);
                break;
            case Story.Night1Badu:
                StartDialogue(night1_badu);
                break;
            case Story.Night1Combat:
                LoadSceneWithPoints(night1_scene, points_per_night_scene);
                break;
            case Story.Night1Ending:
                StartDialogue(night1_ending);
                break;
            case Story.Day2TaxCollector:
                StartDialogue(day2_tax_collector);
                break;
            case Story.Day2Badu:
                StartDialogue(day2_badu);
                break;
            case Story.Day2BaduPart2:
                StartDialogue(day2_badu_part2);
                break;
            case Story.Night2:
                StartDialogue(night2);
                break;
            case Story.Night2Combat:
                LoadSceneWithPoints(night2_scene, points_per_night_scene);
                break;
            case Story.Night2Ending:
                StartDialogue(night2_ending);
                break;
            case Story.Day3TaxCollector:
                StartDialogue(day3_tax_collector);
                break;
            case Story.Day3BaduTavern:
                StartDialogue(day3_badu);
                break;
            case Story.Night3:
                StartDialogue(night3);
                break;
            case Story.Night3Combat:
                LoadSceneWithPoints(night3_scene, points_per_night_scene);
                break;
            case Story.Night3Final:
                StartDialogue(night3_final);
                break;
            case Story.Night3BaduCombat:
                SceneManager.LoadScene(badu_combat);
                break;
            

        }
    }

    public void DialogueFinished()
    {
        switch (current_story)
        {
            case Story.Day1TaxCollector:
                current_story = Story.Day1Badu;
                break;
            case Story.Day1Badu:
                current_story = Story.Night1Badu;
                break;
            case Story.Night1Badu:
                current_story = Story.Night1Combat;
                break;
            case Story.Night1Ending:
                current_story = Story.Day2TaxCollector;
                break;
            case Story.Day2TaxCollector:
                current_story = Story.Day2Badu;
                break;
            case Story.Day2Badu:
                current_story = Story.Day2BaduPart2;
                break;
            case Story.Day2BaduPart2:
                current_story = Story.Night2;
                break;
            case Story.Night2:
                current_story = Story.Night2Combat;
                break;
            case Story.Night2Ending:
                current_story = Story.Day3TaxCollector;
                break;
            case Story.Day3TaxCollector:
                current_story = Story.Day3BaduTavern;
                break;
            case Story.Day3BaduTavern:
                current_story = Story.Night3;
                break;
            case Story.Night3:
                current_story = Story.Night3Combat;
                break;
            case Story.Night3Final:
                current_story = Story.Night3BaduCombat;
                break;
                

        }
        StartCurrentPart();
    }

    public void CombatCompleted()
    {
        switch (current_story)
        {
            case Story.Night1Combat:
                current_story = Story.Night1Ending;
                break;
            case Story.Night2Combat:
                current_story = Story.Night2Ending;
                break;
            case Story.Night3Combat:
                current_story = Story.Night3Final;
                break;
            case  Story.Night3BaduCombat:
                StartEnding(Endings.Victory);
                return;
        }

        TransitionController.Instance.LoadWithCircleWipe(dialogue_scene);
    }

    public void StartEnding(Endings ending)
    {
        current_ending = ending;
        Time.timeScale = 1f;
        SceneManager.LoadScene(ending_scene);
    }

    public bool IsFinalCombat()
    {
        return current_story == Story.Night3BaduCombat;
    }
    
}
