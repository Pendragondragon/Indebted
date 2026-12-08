using UnityEngine;

public class DialogueAudio : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource dialogueAudioSource;
    [SerializeField] private AudioSource lineAudioSource;

    public void PlayDialogueAudio(NPCDialogue dialogue)
    {
        if (dialogueAudioSource == null || dialogue == null) return;

        dialogueAudioSource.Stop();
        dialogueAudioSource.clip = null;

        if (dialogue.dialogue_clip != null)
        {
            dialogueAudioSource.clip = dialogue.dialogue_clip;
            dialogueAudioSource.volume = dialogue.dialogue_volume;
            dialogueAudioSource.loop = dialogue.loop_dialogue_audio;
            dialogueAudioSource.Play();
        }
    }

    public void PlayLineAudio(DialogueLine line, NPCDialogue dialogue)
    {
        if (lineAudioSource == null) return;

        lineAudioSource.Stop();

        AudioClip clipToPlay = line.clip != null
            ? line.clip
            : (dialogue != null ? dialogue.dialogue_clip : null);

        if (clipToPlay == null)
        {
            Debug.LogWarning($"No AudioClip assigned for dialogue_index {line.dialogue_index} on {(dialogue != null ? dialogue.name : "null dialogue")}.");
            return;
        }

        float volume;
        if (line.clip != null)
        {
            // Treat 0f as unset/default 1f so unadjusted lines aren't silent
            volume = line.clip_volume > 0f ? line.clip_volume : 1f;
        }
        else
        {
            volume = dialogue != null ? dialogue.dialogue_volume : 1f;
        }

        lineAudioSource.volume = 1f;
        lineAudioSource.PlayOneShot(clipToPlay, volume);
    }

    public void PlayLineByDialogueIndex(int dialogueIndex, NPCDialogue dialogue)
    {
        if (dialogue == null) return;

        if (dialogue.TryGetLineByIndex(dialogueIndex, out DialogueLine line))
        {
            PlayLineAudio(line, dialogue);
        }
        else
        {
            Debug.LogWarning($"Could not find DialogueLine with dialogue_index {dialogueIndex} in {dialogue.name}.");
        }
    }

    public void StopDialogueAudio()
    {
        if (dialogueAudioSource != null) dialogueAudioSource.Stop();
        if (lineAudioSource != null) lineAudioSource.Stop();
    }
}