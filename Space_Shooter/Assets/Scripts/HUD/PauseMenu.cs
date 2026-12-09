using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject pauseMenu;

    public static bool isPaused=false;

    public static void SetPause(bool paused){
        isPaused=paused;
    }
    public void Pause(){
        Time.timeScale=0f;
        pauseButton.SetActive(false);
        pauseMenu.SetActive(true);
        SetPause(true);
    }

    public void Quit(){
        Time.timeScale=1f;
        LevelLoader.Instance.StartNewLevel(SceneManager.GetActiveScene().buildIndex-1);
        SetPause(false);
    }

    public void Resume(){
        Time.timeScale=1f;
        pauseButton.SetActive(true);
        pauseMenu.SetActive(false);
        SetPause(false);
    }

}
