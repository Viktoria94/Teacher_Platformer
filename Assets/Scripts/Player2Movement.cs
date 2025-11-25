using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player2Movement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    private float velocitySign;
    private bool isSpacePressed;

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        Run();
        Jump();
    }

    private void Run()
    {
        velocitySign = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector2(velocitySign * speed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        isSpacePressed = Input.GetKey(KeyCode.Return);
        if(isSpacePressed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, speed);
    }
}
