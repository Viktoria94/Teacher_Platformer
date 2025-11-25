using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CommonButtons : MonoBehaviour
{
    public void GoToMainMenu(){
        SceneManager.LoadSceneAsync(0);
    }
}
