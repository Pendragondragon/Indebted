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
        
        dialogue_ui.SetNpcInfo(dialogue_data.npc_name,dialogue_data.npc_sprite);
        dialogue_ui.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    void NextLine()
    {
        if (is_typing)
        {
            StopAllCoroutines();
            dialogue_ui.SetDialogueText(dialogue_data.dialogue_lines[dialogue_index]);
            is_typing = false;
        }
        
        dialogue_ui.ClearChoices();

        if (dialogue_data.end_dialogue_lines.Length > dialogue_index &&
            dialogue_data.end_dialogue_lines[dialogue_index])
        {
            EndDialogue();
            return;
        }

        foreach (DialogueChoice choice in dialogue_data.choices)
        {
            if (choice.dialogue_index == dialogue_index)
            {
                DisplayChoices(choice);
                return;
            }
        }

        if (dialogue_data.next_line.Length > dialogue_index && dialogue_data.next_line[dialogue_index] != -1)
        {
            dialogue_index = dialogue_data.next_line[dialogue_index];
        }
        else
        {
            dialogue_index++;
        }
        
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
            int next_index = choice.next_dialogue_indexes[i];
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
        StartCoroutine(TypeLine());
    }
    
    public void EndDialogue()
    {
        StopAllCoroutines();
        is_dialogue_active = false;
        dialogue_ui.SetDialogueText("");
        dialogue_ui.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }
    
    IEnumerator TypeLine()
    {
        is_typing = true;
        dialogue_ui.SetDialogueText("");

        foreach (char letter in dialogue_data.dialogue_lines[dialogue_index])
        {
            dialogue_ui.SetDialogueText(dialogue_ui.dialogue_text.text += letter);
            yield return new WaitForSeconds(dialogue_data.typing_speed);
        }
        
        is_typing = false;
        
    }
    
}
