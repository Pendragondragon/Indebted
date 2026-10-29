using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class MinionHP : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Camera cam; // Renamed from 'camera' to avoid naming conflicts
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;

    public void UpdateHealthBar(float currentValue, float maxValue)
    {
        if (slider != null && maxValue > 0)
        {
            slider.value = currentValue / maxValue;
        }
    }

    void Update()
    {
        if (cam != null)
        {
            transform.rotation = cam.transform.rotation;
        }

        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}