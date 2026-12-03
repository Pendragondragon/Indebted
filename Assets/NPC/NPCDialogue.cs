using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NPCDialogue", menuName = "Scriptable Objects/NPCDialogue")]
public class NPCDialogue : ScriptableObject
{
    public float typing_speed;
    public DialogueLine[] dialogue_lines;
    public DialogueChoice[] dialogue_choices;
    public bool[] end_dialogue_lines;
}

[System.Serializable]
public struct DialogueLine
{
    public int dialogue_index;
    public string speaker_name;
    public Sprite speaker_sprite;
    [TextArea(10,10)]public string dialogue_text;
    public bool is_narrator;
    public AudioClip clip;
}

public enum DialogueEndingChoice
{
    Combat,
    Pacifist
}

[System.Serializable]
public class DialogueChoice
{
    public int dialogue_index;
    public String[] choices;
    public int[] next_dialogue_index;
    public DialogueEndingChoice[] ending_choice;
}