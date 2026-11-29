using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Npc : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogue_data;
    private DialogueController dialogue_ui;
    private int dialogue_index;
    private bool is_typing;
    private bool is_dialogue_active;
    
    private void Start()
    {
        dialogue_ui = DialogueController.Instance;
        
    }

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
        
        dialogue_ui.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    void NextLine()
    {
        if (is_typing)
        {
            StopAllCoroutines();
            dialogue_ui.SetDialogueText(dialogue_data.dialogue_lines[dialogue_index].dialogue_text);
            is_typing = false;
            return;
        }
        
        dialogue_ui.ClearChoices();
        
        if (dialogue_data.end_dialogue_lines != null && dialogue_index < dialogue_data.end_dialogue_lines.Length && dialogue_data.end_dialogue_lines[dialogue_index])
        {
            EndDialogue();
            return;
        }
        
        foreach (DialogueChoice choice in dialogue_data.dialogue_choices)
        {
            if (choice.dialogue_index == dialogue_index)
            {
                DisplayChoices(choice);
                return;
            }
        }

        dialogue_index++;
        
        
        if (dialogue_index < dialogue_data.dialogue_lines.Length)
        {
            DisplayCurrentLine();    
        }
        else
        {
            EndDialogue();
        }
        
    }
    
    void DisplayChoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int next_index = choice.next_dialogue_index[i];
            dialogue_ui.CreateChoiceButton(choice.choices[i],() => ChooseOption(next_index));
        }
    }

    void ChooseOption(int next_index)
    {
        dialogue_index = next_index;
        dialogue_ui.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        DialogueLine current_line = dialogue_data.dialogue_lines[dialogue_index];
        dialogue_ui.SetNpcInfo(current_line.speaker_name,current_line.speaker_sprite, current_line.is_narrator);
        StartCoroutine(TypeLine(current_line.dialogue_text));
    }
    
    public void EndDialogue()
    {
        StopAllCoroutines();
        is_dialogue_active = false;
        dialogue_ui.SetDialogueText("");
        dialogue_ui.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }
    
    IEnumerator TypeLine(string text_line)
    {
        is_typing = true;
        dialogue_ui.SetDialogueText("");

        foreach (char letter in text_line)
        {
            dialogue_ui.SetDialogueText(dialogue_ui.dialogue_text.text += letter);
            yield return new WaitForSeconds(dialogue_data.typing_speed);
        }
        
        is_typing = false;
        
    }
    
}
