using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttributeSlot : MonoBehaviour
{
    public AttributeType type;

    [Header("UI Elements")]
    public TMP_Text value_text;
    public Button increase_button;
    public Button decrease_button;
    public Slider slider;

    private ProgressionMenu manager;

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