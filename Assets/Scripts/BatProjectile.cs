using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatProjectile : Projectile
{
    

    // Update is called once per frame
    void Update()
    {
        Fly(-speed);
    }


    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);

         if (collision.tag == "Player") 
        { 
            collision.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }

}
