using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Vector2 move;
    public InputAction move_action;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move_action.Enable();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    void Movement()
    {
        UnityEngine.Vector3 pos;
        float movH;
        pos = transform.position;
        Vector3 scalePlayer = transform.localScale;

        if (Input.GetAxis("Horizontal") > 0 || Input.GetAxis("Horizontal") < 0)
        {
            movH = Input.GetAxis("Horizontal");
            pos = pos + new UnityEngine.Vector3(movH * 10.0f * Time.deltaTime, 0.0f, 0.0f);
        }
        
        if(Input.GetAxis("Horizontal") < 0 && scalePlayer.x > 0)
        {
            scalePlayer.x = -1 * scalePlayer.x;
        }
        
        if(Input.GetAxis("Horizontal") > 0 && scalePlayer.x < 0)
        {
            scalePlayer.x = -1 * scalePlayer.x;
        }

        transform.localScale = scalePlayer;
        
        transform.position = pos;
    }

}
