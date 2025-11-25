using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public int damage;
    
    protected bool hasHit;
    private Animator animator;
    private Rigidbody2D rb;


    // Start is called before the first frame update
    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

    }

    protected void Fly(float _velocity){
        if (hasHit)
            rb.linearVelocity = Vector2.zero;
        else rb.linearVelocity = new Vector2(_velocity, 0);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        hasHit = true;
        animator.SetTrigger("explode");
    }


    private void Destroy()
    {
        Destroy(gameObject);
    }

}
