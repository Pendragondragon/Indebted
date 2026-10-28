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
    public bool[] auto_progress_line;
    public float auto_progress_delay = 1.5f;
}
