using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PortalPlusHearts : MonoBehaviour
{
    public GameObject exit;
    private PlayerHealth playerHealth;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag=="Player"){
            other.transform.position = exit.transform.position;
            playerHealth = other.GetComponent<PlayerHealth>();
            playerHealth.Heal(playerHealth.health);
            
            
        }
    }
}
