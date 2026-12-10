using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField] private GameObject playAgainButton;
    [SerializeField] private GameObject goToInitialMenuButton;
    [SerializeField] private PauseMenu pauseMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void NewGame(){
        LevelLoader.Instance.StartNewLevel(SceneManager.GetActiveScene().buildIndex);
        
        PauseMenu.isPaused=false;
    }

    // Update is called once per frame
    public void GoToInitialMenu(){
        LevelLoader.Instance.StartNewLevel(SceneManager.GetActiveScene().buildIndex-1);
    }
}
