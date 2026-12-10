using System;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NPCDialogue", menuName = "Scriptable Objects/NPCDialogue")]
public class NPCDialogue : ScriptableObject
{
    public float typing_speed;

    [Header("Dialogue Audio")]
    public AudioClip dialogue_clip;
    [Range(0f, 1f)] public float dialogue_volume = 1f;
    public bool loop_dialogue_audio = false;

    public DialogueLine[] dialogue_lines;
    public DialogueChoice[] dialogue_choices;
    public bool[] end_dialogue_lines;

    public bool TryGetLineByIndex(int targetIndex, out DialogueLine foundLine)
    {
        if (dialogue_lines != null)
        {
            for (int i = 0; i < dialogue_lines.Length; i++)
            {
                if (dialogue_lines[i].dialogue_index == targetIndex)
                {
                    foundLine = dialogue_lines[i];
                    return true;
                }
            }
        }

        foundLine = default;
        return false;
    }
}

[System.Serializable]
public struct DialogueLine
{
    public int dialogue_index;
    public string speaker_name;
    public Sprite speaker_sprite;
    [TextArea(10, 10)] public string dialogue_text;
    public bool is_narrator;
    public Sprite background;
    
    [Header("Line Audio")]
    public AudioClip clip;
    [Range(0f, 1f)] public float clip_volume;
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
    public string[] choices;
    public int[] next_dialogue_index;
    public DialogueEndingChoice[] ending_choice;
}