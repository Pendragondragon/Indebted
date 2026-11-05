using System;
using TMPro;
using UnityEngine;

public class PopUp : MonoBehaviour
{
    public TMP_Text popup_text;
    private float life_time = 1.5f;
    private float speed = 2.0f;
    private float timer;
    private Color color;

    public void Setup(int amount)
    {
        popup_text.text = amount.ToString();
        color = Color.red;
        popup_text.color = color;
    }

    private void Update()
    {
        transform.position += Vector3.up * (Time.deltaTime * speed);
        timer += Time.deltaTime;
        
        float alpha = 1.0f - timer / life_time;
        popup_text.color = new Color(color.r, color.g, color.b, alpha);

        if (timer >= life_time)
        {
            Destroy(gameObject);
        }
        
    }
    
}
