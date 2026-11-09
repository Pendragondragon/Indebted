using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NPCDialogue", menuName = "Scriptable Objects/NPCDialogue")]
public class NPCDialogue : ScriptableObject
{
    public string npc_name;
    public Sprite npc_sprite;
    public string[] dialogue_lines;
    public float typing_speed = 0.05f;
    public AudioClip voice;
    public float voice_pitch = 1.0f;
    public bool[] end_dialogue_lines;
    public int[] next_line;

    public DialogueChoice[] choices;
}

[System.Serializable]
public class DialogueChoice
{
    public int dialogue_index;
    public string[] choices;
    public int[] next_dialogue_indexes;
}