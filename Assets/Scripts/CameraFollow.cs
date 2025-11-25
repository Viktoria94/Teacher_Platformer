using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform playerTransform;
    public float speed;

    public float minX, minY, maxX, maxY;

    // Start is called before the first frame update
    void Start()
    {
        // transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTransform != null)
        {
            float clampedX = Mathf.Clamp(playerTransform.position.x, minX, maxX);
            float clampedY = Mathf.Clamp(playerTransform.position.y, minY, maxY);

            transform.position = Vector3.Lerp(transform.position, new Vector3(clampedX, clampedY, transform.position.z), speed);
        }
    }
}
