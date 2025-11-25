using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChatBubble : MonoBehaviour
{
    public string[] text;

    public float textCooldown;
    private float cooldownTimer;
    private SpriteRenderer backgroundSR;
    private TextMeshPro textMP;
    private Vector2 textSize;
    public Vector2 offset;
    private int i=0;
    // Start is called before the first frame update
    void Start()
    {
        backgroundSR = transform.Find("Background").GetComponent<SpriteRenderer>();
        textMP = transform.Find("Text").GetComponent<TextMeshPro>();
        
        Setup(text[0]);        
    }



    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.E)&& cooldownTimer > textCooldown){
            
            
            
            if (i<text.Length-1) {
                i++;
            } else
            {
                i=0;
            }
            Setup(text[i]);
            cooldownTimer = 0;
        }

        cooldownTimer += Time.deltaTime;
    }

    private void Setup(string text){
        textMP.SetText(text);
        textMP.ForceMeshUpdate();
        textSize = textMP.GetRenderedValues(false);
        backgroundSR.size = textSize+ offset;
        backgroundSR.transform.localPosition = new Vector3(-offset.x/2f,-offset.y/2f);

    }
}
