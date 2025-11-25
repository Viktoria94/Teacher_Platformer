using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Example : MonoBehaviour
{

public float number1;
public float number2;
private float sum;
private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.mass = number1;
    }

    // Update is called once per frame
    void Update()
    {
    }

    float Add(float summand1, float summand2){
        return summand1 + summand2;
    }
}
