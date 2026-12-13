using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * Classe responsável pela gestão do sistema de diálogos.
 * Controla a apresentação do texto, nome e imagem das personagens, a imagem de fundo e as opções de diálogo.
 */
public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance { get; private set; }
    
    public GameObject dialogue_panel;
    public TMP_Text dialogue_text;
    public TMP_Text name_text;
    public Image image;
    public Image image_background;
    
    public Transform choice_container;
    public GameObject choice_button_prefab;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
           Destroy(gameObject); 
        }
    }
    
    //Controla a visibilidade da interface de diálogo.
    public void ShowDialogueUI(bool show)
    {
        dialogue_panel.SetActive(show);
    }

    /*
     * Atualiza as informações da personagem ou narrador.
     * Quando se trata de um narrador, remove o nome e esconde a imagem da personagem.
     * Caso contrário, apresenta os dados da personagem na interface.
     */
    public void SetNpcInfo(string npc_name, Sprite npc_sprite, Sprite background, bool is_narrator)
    {
        if (is_narrator)
        {
            name_text.text = "";
            image.sprite = null;
            image.enabled = false;
        }
        else
        {
            name_text.text = npc_name;
            image.sprite = npc_sprite;
            image.enabled = true;
        }
        image_background.sprite = background;
    }

    //Atualiza o texto apresentado na caixa de diálogo.
    public void SetDialogueText(string text)
    {
        dialogue_text.text = text;
    }
    
    //Remove todas as opções de diálogo atualmente apresentadas.
    public void ClearChoices()
    {
        foreach (Transform child in choice_container)
        {
            Destroy(child.gameObject);
        }
    }

    //Cria o botão para a opção de diálogo.
    public void CreateChoiceButton(string choice_text, UnityEngine.Events.UnityAction on_click)
    {
        GameObject button = Instantiate(choice_button_prefab, choice_container);
        button.GetComponentInChildren<TMP_Text>().text = choice_text;
        button.GetComponent<Button>().onClick.AddListener(on_click);
    }
    
}
