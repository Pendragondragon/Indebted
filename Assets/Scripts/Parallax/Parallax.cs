using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/*
 * Classe responsável por controlar o efeito Parallax nos elementos do cenário.
 * Permite ajustar a intensidade do efeito e definir limites em x para impedir que os elementos
 * ultrapassem determinadas posições.
 */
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

    /*
     * Calcula o movimento da câmara e aplica o efeito Parallax ao elemento.
     * Atualiza apenas a posição em x do objeto.
     * Caso os limites estejam ativos, restringe a posição em x entre minX e maxX.
     */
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

    /*
     * Propriedade responsável por calcular o deslocamento da câmara.
     * Compara a posição atual da câmara com a posição guardada anteriormente, atualiza essa posição e
     * define a intensidade do efeito Parallax.
     */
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