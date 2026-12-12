using System;
using UnityEngine;
using UnityEngine.UI;

public class Cooldown : MonoBehaviour
{
    [SerializeField] Image cooldown_image;
    public bool cooldown_over => cooldown_image.fillAmount == 0;
    private float cooldown_time;
    private float cooldown_duration;
    
    /*
     * Enquanto existir tempo de recarga, decrementa o tempo restante e atualiza o preenchimento da imagem
     * de acordo com a proporção entre o tempo restante e a duração total do cooldown.
     */
    private void Update()
    {
        if (cooldown_time > 0)
        {
            cooldown_time -= Time.deltaTime;
            cooldown_image.fillAmount = cooldown_time / cooldown_duration;
        }
    }

    //Inicia o tempo de recarga de uma habilidade.
    public void StartCooldown(float duration)
    {
       cooldown_time = duration;
       cooldown_duration  = duration;
       cooldown_image.fillAmount = 1;
    }
}
