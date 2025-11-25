using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PortalMinuHearts : MonoBehaviour
{
    public GameObject exit;
    private PlayerHealth playerHealth;
    // Start is called before the first frame update
    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag=="Player"){
            other.transform.position = exit.transform.position;
            if(playerHealth.health==1){
                playerHealth.TakeDamage(1);
            }else{
                playerHealth.TakeDamage((int)playerHealth.health/2);
            }
            
            
        }
    }
}
