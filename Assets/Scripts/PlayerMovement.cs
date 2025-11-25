using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    private float velocitySign;
    private bool isSpacePressed;
    private Animator animator;
    private float defaultScaleX;
    private bool isGrounded;
    static private float TINY_NUMBER=0.000001f;
    public AudioClip audioJump;

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        defaultScaleX = transform.localScale.x;
    }

    // Update is called once per frame
    private void Update()
    {
        Run();
        Jump();
        Fall();
       
    }

    private void Run()
    {
        velocitySign = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(velocitySign * speed, rb.linearVelocity.y);

        if(velocitySign < 0)
            transform.localScale = new Vector3(-defaultScaleX, transform.localScale.y, transform.localScale.z);
        else if(velocitySign > 0) 
            transform.localScale = new Vector3(defaultScaleX, transform.localScale.y, transform.localScale.z);

        animator.SetBool("isRun", Mathf.Approximately(velocitySign, 0)==false);
    }

    private void Jump()
    {
        isSpacePressed = Input.GetKey(KeyCode.Space);
        if(isSpacePressed && isGrounded){
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, speed*3);
            isGrounded=false;
            SoundManager.instance.PlaySound(audioJump);
        }
        animator.SetBool("isJumping", rb.linearVelocity.y > TINY_NUMBER);
    }

    private void Fall(){
        animator.SetBool("isFalling", rb.linearVelocity.y < -TINY_NUMBER);
    }
  
    private void OnCollisionEnter2D(Collision2D other) {
        if(other.gameObject.tag=="Ground")
        {
            isGrounded=true;
        }
    }

}
