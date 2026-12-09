using UnityEngine;

public class LinkToLevelLoader : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;

    private BackgroundVolume backgroundVolume;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake(){
        if(levelLoader==null){
            levelLoader=LevelLoader.Instance;
        }
        backgroundVolume=levelLoader.background;
    }

    public void UpdateVolume(float newVolume){
        backgroundVolume.SetNewVolume(newVolume);
    }




    // Update is called once per frame
    void Update()
    {
        
    }
}
