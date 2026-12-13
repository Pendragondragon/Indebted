using System;
using System.Collections;
using UnityEngine;

/*
 * Classe responsável por controlar o efeito de Hit Stop durante o combate.
 * Consiste numa interrupção temporária da velocidade normal do jogo.
 */
public class HitStop : MonoBehaviour
{
   public static HitStop Instance;
   private Coroutine hit_stop;
   
   private void Awake()
   {
       if (Instance == null)
       {
           Instance = this;
       }
       else
       {
           Destroy(gameObject);
       }
       
   }

   /*
    * Inicia o efeito de Hit Stop durante o tempo indicado.
    * Verifica se já existe uma coroutine de Hit Stop em execução e interrompe-a antes de iniciar uma nova.
    */
   public void Stop(float duration)
   {
       if (hit_stop != null)
       {
           StopCoroutine(hit_stop);
       }
       hit_stop = StartCoroutine(HitStopCoroutine(duration));
       
   }

   /*
    * Executa o efeito de Hit Stop.
    * Reduz temporariamente o Time.timeScale, diminuindo a velocidade de execução do jogo.
    * Aguarda a duração indicada em tempo real e repõe o Time.timeScale para 1,
    * restabelecendo a velocidade normal.
    * No final, limpa a referência à coroutine.
    */
   private IEnumerator HitStopCoroutine(float duration)
   {
      Time.timeScale = 0.05f;
      yield return new WaitForSecondsRealtime(duration);
      Time.timeScale = 1.0f;
      hit_stop = null;
      
   }
   
}
