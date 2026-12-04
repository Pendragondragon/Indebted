using TMPro;
using UnityEngine;

public class StatSlot : MonoBehaviour
{
    public string display_name;
    [SerializeField] private TMP_Text name_text;
    [SerializeField] private TMP_Text value_text;
    [SerializeField] private TMP_Text preview_text;

    private void Awake()
    {
        if (name_text != null)
        {
            name_text.text = display_name;
        }
    }

    public void Refresh(float base_value, float preview_value)
    {
        if (value_text != null)
        {
            value_text.text = preview_value.ToString("F1");
        }

        if (preview_text == null)
        {
            return;
        }

        float diff = preview_value - base_value;

        if (diff > 0f)
        {
            preview_text.text = "+" + diff.ToString("F1");
        }
        else if (diff < 0f)
        {
            preview_text.text = diff.ToString("F1");
        }
        else
        {
            preview_text.text = "";
        }
    }
}