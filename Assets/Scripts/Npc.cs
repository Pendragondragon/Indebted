using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Npc : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogue_data;
    public GameObject dialogue_panel;
    public TMP_Text dialogue_text;
    public TMP_Text name_text;
    public Image image;
    private int dialogue_index;
    private bool is_typing;
    private bool is_dialogue_active;

    public void Interact()
    {
        if (dialogue_data == null)
        {
            return;
        }

        if (is_dialogue_active)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    public bool CanInteract()
    {
        return !is_dialogue_active;
    }
    
    void StartDialogue()
    {
        is_dialogue_active = true;
        dialogue_index = 0;
        
        name_text.SetText(dialogue_data.npc_name);
        image.sprite = dialogue_data.npc_sprite;
        dialogue_panel.SetActive(true);
        PauseController.SetPause(true);

        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        if (is_typing)
        {
            StopAllCoroutines();
            dialogue_text.SetText(dialogue_data.dialogue_lines[dialogue_index]);
            is_typing = false;
        }else if (++dialogue_index < dialogue_data.dialogue_lines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        is_dialogue_active = false;
        dialogue_text.SetText("");
        dialogue_panel.SetActive(false);
        PauseController.SetPause(false);
    }
    
    IEnumerator TypeLine()
    {
        is_typing = true;
        dialogue_text.SetText("");

        foreach (char letter in dialogue_data.dialogue_lines[dialogue_index])
        {
            dialogue_text.text += letter;
            yield return new WaitForSeconds(dialogue_data.typing_speed);
        }
        
        is_typing = false;

        if (dialogue_data.auto_progress_line.Length > dialogue_index && dialogue_data.auto_progress_line[dialogue_index])
        {
            yield return new WaitForSeconds(dialogue_data.auto_progress_delay);
            NextLine();
        }
    }
    
}
