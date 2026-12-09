using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int numberOfKills=0;
    [SerializeField] private int score=0;

    [SerializeField] private int actualLevel=1;

    //[SerializeField] private EnemyInstantiator prefabInstantiator;

    //[SerializeField] private List<EnemyStats> enemiesAvailables;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void ReCalculateLevel(){
        actualLevel=numberOfKills/10+1;
    }
}
