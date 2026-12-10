using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance;
    public Animator animator;
    public float transitionTime=1f;

    [SerializeField] private AudioClip audioTransition;
    [SerializeField] private AudioClip audioBackgroundMenu;
    [SerializeField] private AudioClip audioGameOver;

    private static void SetInstance(LevelLoader level){
        LevelLoader.Instance=level;
    }
    [SerializeField] public BackgroundVolume background;
    
//SINGLETON:
//Al pasarlo a una instancia, podemos utilizar esto para aplicar todas las transiciones
    private void Awake(){
        if(LevelLoader.Instance==null){
            SetInstance(this);
            DontDestroyOnLoad(this.gameObject);
        }else{
            Destroy(this.gameObject);
        }
    }

    public void StartNewLevel(int levelIndex){
        StartCoroutine(MakeTransition(levelIndex));
    }

    IEnumerator MakeTransition(int levelIndex){
        background.AudioSource.PlayOneShot(audioTransition, background.AudioSource.volume);
        animator.SetTrigger("Start");
        yield return new WaitForSecondsRealtime(transitionTime);
        SceneManager.LoadScene(levelIndex);
        animator.SetTrigger("End");

        UpdateBackgroundMusic(levelIndex,false);
        
    }

    void UpdateBackgroundMusic(int levelIndex,bool isGameOver){
        if(levelIndex>=0 && !isGameOver){
            background.UpdateAudioClip(audioBackgroundMenu);
            background.AudioSource.loop=true;
        }else{
            background.UpdateAudioClip(audioGameOver);
            background.AudioSource.loop=true;
        }
    }

    public void TriggerGameOver(){
        UpdateBackgroundMusic(0,true);
    }

    public void UpdateVolume(float newVolume){
        background.SetNewVolume(newVolume);
    }
}
