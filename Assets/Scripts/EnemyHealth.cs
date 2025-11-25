using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class EnemyHealth : Health
{
    public AudioClip audioExplode;
    private void OnEnable() {
        
            health=maxHealth;
        
    }


    public override void TakeDamage(int _damageAmount){
        base.TakeDamage(_damageAmount);
        if (health <= 0)
        {
            try
            {
                this.GetComponent<BearMovem>().speed=0;
            }
            catch (NullReferenceException)
            {
                this.GetComponent<BatMovement>().speed=0;
            }
            animator.SetTrigger("explode");
            SoundManager.instance.PlaySound(audioExplode);
        }
    }
}
