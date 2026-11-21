using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Parallax : MonoBehaviour
{
    [SerializeField] [Range(0f, 1f)] float lagAmount = 0f;
    Vector3 prevCameraPos;
    Transform cam;
    Vector3 targPos;
    public float parallaxAmount;

    [SerializeField] private bool use_bounds;
    [SerializeField] public float minX;
    [SerializeField] public float maxX;
    
    private float ParallaxAmount => 1f - lagAmount;

    private void Awake()
    {
        cam = Camera.main.transform;
        prevCameraPos = cam.position;
    }

    private void LateUpdate()
    {
        Vector3 movement = CameraMovement;
        if(movement == Vector3.zero){
            return;
        }
        
        float new_posX = transform.position.x + movement.x * parallaxAmount;
        if (use_bounds)
        {
            new_posX = Mathf.Clamp(new_posX, minX, maxX);
        }

        targPos = new Vector3(new_posX, transform.position.y, transform.position.z);
        transform.position = targPos;
    }

    Vector3 CameraMovement
    {
        get
        {
            Vector3 movement = cam.position - prevCameraPos;
            prevCameraPos = cam.position;
            parallaxAmount = ParallaxAmount;
            return movement;
        }
    }

}