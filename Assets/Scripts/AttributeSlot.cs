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
      increase_button.onClick.AddListener(() => manager.ModifyAttributeValue(type,1));
      decrease_button.onClick.AddListener(() => manager.ModifyAttributeValue(type,-1));
   }

   public void Refresh()
   {
      int preview_value = manager.GetAttributeValue(type, true);
      value_text.text = preview_value.ToString();
      
      slider.maxValue = 20;
      slider.value = preview_value;
   }
   
}
