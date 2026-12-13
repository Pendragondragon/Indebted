using System;
using System.Collections;
using UnityEngine;

/*
 * Classe responsável por controlar o efeito visual de dano.
 * Altera temporariamente o material do SpriteRenderer para apresentar  o efeito de dano e,
 * após um curto intervalo de tempo, repõe o material original.
 */
public class HitFlash : MonoBehaviour
{
    private Material original_mat;
    private SpriteRenderer sr;
    
    [SerializeField] private Material damage_mat;
    private float damage_duration = 0.15f;
    private Coroutine hit_flash;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        original_mat = sr.material;
        
    }

    /*
     * Inicia o efeito visual de dano.
     * Verifica se já existe uma coroutine de Hit Flash em execução e interrompe-a antes de iniciar uma nova.
     */
    public void OnDamage()
    {
        if (hit_flash != null)
        {
            StopCoroutine(hit_flash);
        }
        hit_flash = StartCoroutine(Flash());
    }

    /*
     * Executa o efeito visual de dano.
     * Substitui temporariamente o material original pelo material de dano.
     * No final, limpa a referência à coroutine.
     */
    private IEnumerator Flash()
    {
        sr.material = damage_mat;
        yield return new WaitForSecondsRealtime(damage_duration);
        sr.material = original_mat;
        hit_flash = null;
    }
    
}
