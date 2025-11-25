using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawning : MonoBehaviour
{
    public Vector2 lastCheckpointPosition;
    public GameObject[] Enemies;
    private PlayerHealth playerHealth;
    private GameObject player;
    // private int maxHealth;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerHealth = player.GetComponent<PlayerHealth>();
        // maxHealth = playerHealth.health;
        lastCheckpointPosition = player.transform.position;
        Enemies = GameObject.FindGameObjectsWithTag("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
    
    }

    public void Respawn(){
      
        
        if(Enemies.Length!=0){

        
            for (int i = 0; i < Enemies.Length; i++)
            {
                Enemies[i].SetActive(true);
                

            }

        }
        // this.GetComponent<DayNightMode>().enabled=true;
        
        player.transform.position = lastCheckpointPosition;
        // playerHealth.Heal(maxHealth);
        playerHealth.Heal(playerHealth.maxHealth);
        player.SetActive(true);
    }
}
