using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DayNightMode : MonoBehaviour
{
    public float dayDuration, nightDuration;
    private float timer;
    public bool isDayMode;
    public GameObject night;
    private GameObject[] Enemies;
    private BatMovement batMovement;
    private BearMovem bearMovement;
    private BearAttack enemyAttack;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        
       
        if(isDayMode&&timer>dayDuration){
            night.SetActive(true);
            ImproveEnemies(true);
            isDayMode=false;
            timer=0;
        }
        if(!isDayMode&&timer>nightDuration){
            night.SetActive(false);
            ImproveEnemies(false);
            isDayMode=true;
            timer=0;
        }

        timer+= Time.deltaTime;
    }

    void ImproveEnemies(bool needToImvrove){
        if(needToImvrove){
            Enemies=GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < Enemies.Length; i++)
            {
                try
                {
                    batMovement=Enemies[i].GetComponent<BatMovement>();
                    batMovement.speed=batMovement.speed*2;
                    
                }
                catch (NullReferenceException)
                {
                    bearMovement=Enemies[i].GetComponent<BearMovem>();
                    bearMovement.speed=bearMovement.speed*2;
                    
                }

                enemyAttack=Enemies[i].GetComponent<BearAttack>();
                enemyAttack.damage=enemyAttack.damage*2;
                
            }
        }else
        {
            Enemies=GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < Enemies.Length; i++)
            {
                try
                {
                    batMovement=Enemies[i].GetComponent<BatMovement>();
                    batMovement.speed=batMovement.speed/2;
                    
                }
                catch (NullReferenceException)
                {
                    bearMovement=Enemies[i].GetComponent<BearMovem>();
                    bearMovement.speed=bearMovement.speed/2;
                }

                enemyAttack=Enemies[i].GetComponent<BearAttack>();
                enemyAttack.damage=enemyAttack.damage/2;
            }
        }
    }

}
