using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCChat : MonoBehaviour
{
    public GameObject chatBubble;
    public GameObject sign;
    // public GameObject chatPoint;
    private bool isPlayerDetected;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    { 
        if(isPlayerDetected&&Input.GetKey(KeyCode.E)){
            chatBubble.SetActive(true);
            sign.SetActive(false);
        }
        if(!isPlayerDetected) chatBubble.SetActive(false);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision.tag == "Player") 
        { 
            isPlayerDetected=true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision){
            if (collision.tag == "Player") 
        { 
            isPlayerDetected=false;
        }
    }
}
