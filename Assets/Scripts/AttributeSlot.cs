using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * Classe responsável pela gestão de cada espaço de atributo no menu de atributos e estatísticas do jogador.
 * Atualiza o valor de cada atributo no menu de progressãoe e
 * configura os botões para aumentar ou diminuir os seus valores.
 */
public class AttributeSlot : MonoBehaviour
{
    public AttributeType type;
    
    public TMP_Text value_text;
    public Button increase_button;
    public Button decrease_button;
    public Slider slider;

    private ProgressionMenu manager;

    /*
     * Recebe e guarda a referência ao ProgressionMenu, permitindo que o
     * espaço de atributo aceda aos seus métodos.
     * Configura os botões para aumentar ou diminuir o valor do atributo correspondente.
     */
    public void Setup(ProgressionMenu manager)
    {
        this.manager = manager;

        if (increase_button != null)
        {
            increase_button.onClick.RemoveAllListeners();
            increase_button.onClick.AddListener(() => manager.ModifyAttributeValue(type, 1));
        }

        if (decrease_button != null)
        {
            decrease_button.onClick.RemoveAllListeners();
            decrease_button.onClick.AddListener(() => manager.ModifyAttributeValue(type, -1));
        }
    }

    //Atualiza o texto e o Slider para apresentar o valor correspondente do atributo.
    public void Refresh()
    {
        if (manager == null)
        {
            return;
        }

        int preview_value = manager.GetAttributeValue(type, true);

        if (value_text != null)
        {
            value_text.text = preview_value.ToString();
        }

        if (slider != null)
        {
            slider.maxValue = 20;
            slider.value = preview_value;
        }
    }
}