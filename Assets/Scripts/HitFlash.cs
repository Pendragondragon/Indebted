using System;
using System.Collections;
using UnityEngine;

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

    public void OnDamage()
    {
        if (hit_flash != null)
        {
            StopCoroutine(hit_flash);
        }
        hit_flash = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        sr.material = damage_mat;
        yield return new WaitForSecondsRealtime(damage_duration);
        sr.material = original_mat;
        hit_flash = null;
    }
    
}
