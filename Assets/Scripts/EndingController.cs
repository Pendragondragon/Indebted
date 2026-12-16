using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * Classe responsável pela gestão da cena de final do jogo.
 * Apresenta a imagem e a cor do texto correspondentes ao final alcançado pelo jogador.
 */
public class EndingController : MonoBehaviour
{
    private Image image;
    [SerializeField] private Sprite pacifist_sprite;
    [SerializeField] private Sprite victory_sprite;
    [SerializeField] private Sprite defeated_sprite;
    [SerializeField] private TMP_Text text;
    
    private void Awake()
    {
        image = GetComponent<Image>();
    }

    /*
     * Verifica o final alcançado através do NarrativeManager e
     * seleciona a imagem e a cor do texto correspondentes.
     */
    private void Start()
    {
        switch (NarrativeManager.current_ending)
        {
            case NarrativeManager.Endings.Pacifist:
                image.sprite = pacifist_sprite;
                text.color = Color.white;
                break;
            case NarrativeManager.Endings.Victory:
                image.sprite = victory_sprite;
                text.color = Color.red;
                break;
            case NarrativeManager.Endings.Defeat:
                image.sprite = defeated_sprite;
                text.color = Color.red;
                break;
        }
    }
}
