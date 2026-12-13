using System;
using TMPro;
using UnityEngine;


/*
 * Classe responsável pela apresentação dos pop-ups de dano.
 * Mostra a quantidade de dano causado, faz o texto subir gradualmente e desaparecer
 * ao longo do tempo, destruindo o objeto no final.
 */
public class PopUp : MonoBehaviour
{
    public TMP_Text popup_text;
    private float life_time = 1.5f;
    private float speed = 2.0f;
    private float timer;
    private Color color;

    //Inicializa o pop-up com a quantidade de dano recebida.
    public void Setup(int amount)
    {
        popup_text.text = amount.ToString();
        color = Color.red;
        popup_text.color = color;
    }

    //Faz o texto subir, reduz gradualmente a sua transparência e destrói o objeto quando o tempo termina.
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
