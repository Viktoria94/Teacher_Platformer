using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Health : MonoBehaviour
{
    public int health;
    public int maxHealth;


    protected Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
       
    }

    private void Awake() {
         maxHealth=health;
    }

    public virtual void TakeDamage(int _damageAmount)
    {
        health -= _damageAmount;
    }

    public void Destroy(){
        gameObject.SetActive(false);
    }

}
