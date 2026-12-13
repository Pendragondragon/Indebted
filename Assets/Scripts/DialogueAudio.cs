using UnityEngine;

/*
 * Classe responsável pela gestão dos sons associados ao sistema de diálogos.
 * Gere a reprodução do áudio geral de cada diálogo e dos sons específicos de cada linha.
 */
public class DialogueAudio : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource dialogueAudioSource;
    [SerializeField] private AudioSource lineAudioSource;

    /*
     * Reproduz o áudio geral associado a um diálogo.
     * Interrompe qualquer reprodução anterior e limpa o AudioClip atualmente associado ao AudioSource.
     * Caso exista um áudio definido no NPCDialogue, associa-o  ao AudioSource, configura o volume
     * e a reprodução em loop e inicia a sua reprodução.
     */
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

    /*
     * Reproduz o áudio correspondente a uma linha do diálogo.
     * Verifica se a linha possui um AudioClip próprio.
     * Caso contrário, utiliza o áudio geral definido no NPCDialogue.
     */
    public void PlayLineAudio(DialogueLine line, NPCDialogue dialogue)
    {
        if (lineAudioSource == null) return;

        lineAudioSource.Stop();

        AudioClip clipToPlay = line.clip != null
            ? line.clip
            : (dialogue != null ? dialogue.dialogue_clip : null);
        

        float volume;
        if (line.clip != null)
        {
            volume = line.clip_volume > 0f ? line.clip_volume : 1f;
        }
        else
        {
            volume = dialogue != null ? dialogue.dialogue_volume : 1f;
        }

        lineAudioSource.volume = 1f;
        lineAudioSource.PlayOneShot(clipToPlay, volume);
    }

    //Procura uma linha de diálogo através do seu índice.
    public void PlayLineByDialogueIndex(int dialogueIndex, NPCDialogue dialogue)
    {
        if (dialogue == null) return;

        if (dialogue.TryGetLineByIndex(dialogueIndex, out DialogueLine line))
        {
            PlayLineAudio(line, dialogue);
        }
    }

    //Interrompe a reprodução de todos os áudios associados ao sistema de diálogos.
    public void StopDialogueAudio()
    {
        if (dialogueAudioSource != null) dialogueAudioSource.Stop();
        if (lineAudioSource != null) lineAudioSource.Stop();
    }
}