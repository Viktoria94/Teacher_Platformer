using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatMovement : MonoBehaviour
{
    public float maxY;
    public float minY;
    public float speed;
    private float startSpeed;

    private Rigidbody2D rb;
    private float velocitySign=1;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       
    }

    private void Awake() {
         startSpeed=speed;
    }

    private void OnEnable() {
        speed=startSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        Fly();
    }

    void Fly(){
        if(rb.position.y > maxY) velocitySign = -1;
        if(rb.position.y < minY) velocitySign = 1;

        rb.linearVelocity = new Vector2(0, velocitySign * speed);
    }
}
