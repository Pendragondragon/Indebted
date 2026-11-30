using System;
using System.Collections;
using UnityEngine;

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

   public void Stop(float duration)
   {
       if (hit_stop != null)
       {
           StopCoroutine(hit_stop);
       }
       hit_stop = StartCoroutine(HitStopCoroutine(duration));
       
   }

   private IEnumerator HitStopCoroutine(float duration)
   {
      Time.timeScale = 0.05f;
      yield return new WaitForSecondsRealtime(duration);
      Time.timeScale = 1.0f;
      hit_stop = null;
      
   }
   
}
