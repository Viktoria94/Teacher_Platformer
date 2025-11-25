using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float attackCooldown;
    public GameObject projectile;
    public GameObject projectilePoint;

    private Animator animator;
    private float cooldownTimer=100;
    private Rigidbody2D rb;
    public AudioClip audioAttack;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0) && cooldownTimer > attackCooldown && Mathf.Approximately(rb.linearVelocity.y, 0)){
            Attack();

        }

        cooldownTimer += Time.deltaTime;
    }

    private void Attack(){
        animator.SetTrigger("attack");
        
        
        Instantiate(projectile, projectilePoint.transform.position, Quaternion.identity);
        cooldownTimer = 0;
        SoundManager.instance.PlaySound(audioAttack);
    }
}
