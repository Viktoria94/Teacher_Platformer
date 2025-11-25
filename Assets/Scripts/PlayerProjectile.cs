using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : Projectile
{
    private GameObject player;
    private float velocity;
    public AudioClip audioExplode;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

        player = GameObject.Find("Player");

        if (player.transform.localScale.x < 0){
            velocity = -speed;
            transform.localScale=new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else
            velocity = speed;


    }

    void Update(){
        Fly(velocity);
    }


    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.tag == "Enemy") 
        { 
            collision.GetComponent<EnemyHealth>().TakeDamage(damage); 
        }
        SoundManager.instance.PlaySound(audioExplode);
    }

}
