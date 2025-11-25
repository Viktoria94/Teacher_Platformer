using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatAttack : MonoBehaviour
{
    public float attackCooldown;
    public GameObject projectile;
    public GameObject projectilePoint;

    private float cooldownTimer=100;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(cooldownTimer > attackCooldown){
            Attack();
        }

        cooldownTimer += Time.deltaTime;
    }

    

    private void Attack(){        
        Instantiate(projectile, projectilePoint.transform.position, Quaternion.identity);
        cooldownTimer = 0;
    }
}
