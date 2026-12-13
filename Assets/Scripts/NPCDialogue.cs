using System;
using UnityEngine;
using UnityEngine.UI;

/*
 * Classe responsável por armazenar os dados de cada diálogo.
 * Permite configurar a velocidade de apresentação do texto, os áudios associados ao diálogo
 * e as diferentes linhas de fala.
 * Armazena também as opções de escolha e a informação necessária para determinar a progressão do diálogo
 * e os finais associados.
 */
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

    /*
     * Procura uma linha de diálogo através do índice recebido.
     * Percorre o conjunto de linhas armazenadas e compara o dialogue_index de cada uma com o índice pretendido.
     * Caso encontre uma correspondência, devolve a linha e retorna verdadeiro.
     * Caso contrário, atribui o valor por defeito a foundLine e retorna falso.
     */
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

// Estrutura responsável por armazenar os dados de cada linha  de um diálogo.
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

/*
 * Enumeração responsável por identificar o tipo de consequência associado a uma escolha
 * realizada durante um diálogo.
 */
public enum DialogueEndingChoice
{
    Combat,
    Pacifist
}

//Classe responsável por armazenar as opções de escolha disponíveis numa determinada linha de diálogo.
[System.Serializable]
public class DialogueChoice
{
    public int dialogue_index;
    public string[] choices;
    public int[] next_dialogue_index;
    public DialogueEndingChoice[] ending_choice;
}