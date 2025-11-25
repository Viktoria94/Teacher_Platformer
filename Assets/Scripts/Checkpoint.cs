using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
   
    private Respawning respawning;
    private bool isUsed=false;
    private SpriteRenderer spriteRenderer;
    public AudioClip audioCheckpoint;
 
    // Start is called before the first frame update
    void Start()
    {
        respawning = GameObject.Find("Main Camera").GetComponent<Respawning>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag=="Player"&&!isUsed){
            SaveEnemies();
            SaveCheckPointPosition();
            isUsed=true;
            spriteRenderer.color=Color.cyan;
            SoundManager.instance.PlaySound(audioCheckpoint);
        }
        
    }

    private void SaveEnemies(){
        respawning.Enemies = GameObject.FindGameObjectsWithTag("Enemy");
        
    }

    private void SaveCheckPointPosition(){
        respawning.lastCheckpointPosition = transform.position;
    }

    
}
