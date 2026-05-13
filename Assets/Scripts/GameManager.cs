
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int totalShots = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddShots(int shots)
    {
        totalShots += shots;
    }
    
}