using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearMovem : MonoBehaviour
{
    public float minX;
    public float maxX;
    public float speed;
    private float startSpeed;
    public GameObject mainCamera;

    private Rigidbody2D rb;
    private float velocitySign=1;
    private float defaultScaleX;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultScaleX = transform.localScale.x;
        
    }

    private void Awake() {
        startSpeed=speed;
    }

    private void OnEnable() {
        if(mainCamera.GetComponent<DayNightMode>().isDayMode){
            speed=startSpeed;
        }else
        {
            speed=2*startSpeed;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(rb.position.x>maxX) {
            velocitySign = -1;
            transform.localScale = new Vector3(-defaultScaleX, transform.localScale.y, transform.localScale.z);
        }
            
        if(rb.position.x<minX) {
            velocitySign = 1;
            transform.localScale = new Vector3(defaultScaleX, transform.localScale.y, transform.localScale.z);

        }
            


        rb.linearVelocity = new Vector2(speed*velocitySign, 0);
    }
}
