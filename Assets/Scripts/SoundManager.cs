using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    private AudioSource source;
    // Start is called before the first frame update
    void Start()
    {
        if(instance==null){
            instance=this;
            // DontDestroyOnLoad(gameObject); 
        }else if (instance!=this){
            Destroy(gameObject);
        }
        source = GetComponent<AudioSource>();
      
    }

    public void PlaySound(AudioClip _sound){
        source.PlayOneShot(_sound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
