using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : Health
{

    public Image[] hearts;
    public GameObject mainCamera;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public GameObject deathScreen;
    private bool needToDestroy;
    public AudioClip audioLoseHealth;


    public override void TakeDamage(int _damageAmount){
        base.TakeDamage(_damageAmount);
        

        if (health <= 0)
        {    
            deathScreen.SetActive(true);
            needToDestroy=true;
            // mainCamera.GetComponent<DayNightMode>().enabled=false;
        }

        UpdateHealthUI(health);
        animator.SetTrigger("hurt");
        SoundManager.instance.PlaySound(audioLoseHealth);
    }

    void Update(){
         if(needToDestroy){
            if (this.animator.GetCurrentAnimatorStateInfo(0).IsName("idle"))
            {
                    needToDestroy=false;
                    Destroy();
            } 

        }
    }

    public void Heal(int _healAmount){
        health=Mathf.Clamp(health+_healAmount, 0, maxHealth);
        UpdateHealthUI(health);
    }

    public void UpdateHealthUI(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart;
            } else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
}
