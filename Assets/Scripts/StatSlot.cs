using System;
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
        name_text.text = display_name;
    }

    public void Refresh(float base_value, float preview_value)
    {
        value_text.text = preview_value.ToString("F1");
        float diff = preview_value - base_value;

        if (diff > 0)
        {
            preview_text.text = "+" + diff.ToString("F1");
        }else if (diff < 0)
        {
            preview_text.text = "-" + diff.ToString("F1");
        }
        else
        {
            preview_text.text = "";
        }
    }

}