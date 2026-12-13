using System;
using System.Collections;
using UnityEngine;

/*
 * Classe responsável por controlar o efeito de atordoamento  aplicado ao jogador ou
 * aos inimigos quando recebem dano.
 * Calcula a direção do impulso, aplica uma força ao Rigidbody2D e controla temporariamente
 * o estado de atordoamento da personagem.
 */
public class Knockback : MonoBehaviour
{
    private bool is_stunned;
    private Coroutine stunned;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    /*Aplica o efeito de atordoamento.
     *Calcula a direção do impulso com base na posição do atacante, interrompe um eventual efeito anterior
     * e ativa o estado de atordoamento.
     */
    public void ApplyKnockback(Vector2 attacker_position, float forceX, float forceY, float duration)
    {
        Vector2 direction = (Vector2)transform.position - attacker_position;
        float knockback_direction = Mathf.Sign(direction.x);
        
        if (stunned != null)
        {
            StopCoroutine(stunned);
        }
        
        is_stunned = true;
        
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(knockback_direction * forceX, forceY), ForceMode2D.Impulse);

        
        stunned = StartCoroutine(KnockbackCoroutine(duration));
    }

    public bool IsStunned()
    {
        return is_stunned;
    }
    
    
    //Controla a duração do atordoamento.
    private IEnumerator KnockbackCoroutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        is_stunned = false;
        stunned = null;
    }
}
