using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlideButtons : MonoBehaviour
{
    public GameObject[] slides;
    private int j=0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SkipSlide(){
        if(j==1){
        SceneManager.LoadSceneAsync(2);
        return;
        }
        
        slides[j].SetActive(false);
        slides[j+1].SetActive(true);
        j++;
        
    }

    public void SkipAll(){
        SceneManager.LoadSceneAsync(2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
