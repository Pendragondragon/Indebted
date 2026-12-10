using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Npc : MonoBehaviour
{
    public NPCDialogue dialogue_data;
    private DialogueController dialogue_ui;
    private int dialogue_index;
    private bool is_typing;
    private bool is_dialogue_active;
    private bool is_choosing;
    private bool pacifist_ending;
    private Coroutine typing_coroutine;
    
    private PlyActions actions;

    private void Awake()
    {
        actions = new PlyActions();
    }

    private void OnEnable()
    {
        actions.Player.Interact.Enable();
        actions.Player.Interact.performed += Interacting;
    }

    private void OnDisable()
    {
        actions.Player.Interact.Disable();
        actions.Player.Interact.performed -= Interacting;
    }

    private void Start()
    {
        NarrativeManager.Instance.RegisterDialogue(this);
    }

    public void Dialogue(NPCDialogue new_dialogue)
    {
        if (is_dialogue_active)
        {
            return;
        }

        dialogue_ui = DialogueController.Instance;
        dialogue_data = new_dialogue;
        dialogue_index = 0;
        is_typing = false;
        is_choosing = false;
        is_dialogue_active = true;
        pacifist_ending = false;
        
        dialogue_ui.ClearChoices();
        dialogue_ui.ShowDialogueUI(true);
        DisplayCurrentLine();
    }
    
    void NextLine()
    {
        dialogue_ui.ClearChoices();
        
        if (dialogue_data.end_dialogue_lines != null && dialogue_index < dialogue_data.end_dialogue_lines.Length && dialogue_data.end_dialogue_lines[dialogue_index])
        {
            EndDialogue();
            return;
        }
        
        if(dialogue_data.dialogue_choices != null)
        {
            foreach (DialogueChoice choice in dialogue_data.dialogue_choices)
            {
                if (choice.dialogue_index == dialogue_index)
                {
                    DisplayChoices(choice);
                    return;
                }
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
        is_choosing = true;
        
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int next_index = choice.next_dialogue_index[i];
            DialogueEndingChoice ending_choice = DialogueEndingChoice.Combat;

            if (choice.ending_choice != null && i < choice.ending_choice.Length)
            {
                ending_choice = choice.ending_choice[i];
            }
            
            dialogue_ui.CreateChoiceButton(choice.choices[i], () => ChooseOption(next_index, ending_choice));
        }
    }

    void ChooseOption(int next_index, DialogueEndingChoice  choice)
    {
        is_choosing  = false;

        if (choice == DialogueEndingChoice.Pacifist)
        {
            pacifist_ending = true;
        }
        
        dialogue_index = next_index;
        dialogue_ui.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        if (typing_coroutine != null)
        {
            StopCoroutine(typing_coroutine);
            typing_coroutine = null;
        }
        
        DialogueLine current_line = dialogue_data.dialogue_lines[dialogue_index];
        dialogue_ui.SetNpcInfo(current_line.speaker_name,current_line.speaker_sprite,current_line.background,current_line.is_narrator);
        typing_coroutine = StartCoroutine(TypeLine(current_line.dialogue_text));
    }
    
    public void EndDialogue()
    {
        if (typing_coroutine != null)
        {
            StopCoroutine(typing_coroutine);
            typing_coroutine = null;
        }
        
        is_dialogue_active = false;
        is_typing  = false;
        is_choosing  = false;
        dialogue_ui.ClearChoices();
        dialogue_ui.SetDialogueText("");
        dialogue_ui.ShowDialogueUI(false);

        if (pacifist_ending)
        {
            pacifist_ending = false;
            NarrativeManager.Instance.StartEnding(NarrativeManager.Endings.Pacifist);
        }
        else
        {
            NarrativeManager.Instance.DialogueFinished();   
        }
        
    }

    private void AdvanceDialogue()
    {
        if (!is_dialogue_active || is_choosing)
        {
            return;
        }

        if (is_typing)
        {
            if (typing_coroutine != null)
            {
                StopCoroutine(typing_coroutine);
                typing_coroutine = null;
            }
            
            dialogue_ui.SetDialogueText(dialogue_data.dialogue_lines[dialogue_index].dialogue_text);
            is_typing = false;
            return;
        }
        NextLine();
        
    }

    private void Interacting(InputAction.CallbackContext ctx)
    {
        AdvanceDialogue();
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
        typing_coroutine =  null;
    }
    
}
