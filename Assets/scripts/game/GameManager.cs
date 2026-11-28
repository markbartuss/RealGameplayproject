using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float Gold;
    public float Cubes;

    private EnemySpawner enemyspawner;

    [SerializeField] private List<SpawnerBase> spawners = new List<SpawnerBase>();

   

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += loadscenes;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= loadscenes;
    }
    private void loadscenes(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("scen is " + scene.name);
        spawners.Clear();//clears the list of spawners every new scene so it doesnt do it more times

        SpawnerBase[] foundSpawners = FindObjectsByType<SpawnerBase>();//finds objects thst have spwaner base script on them 

        foreach (SpawnerBase spawner in foundSpawners)
        {
            spawners.Add(spawner);//adds the spawners when found to list
        }
        spawning();

    }

    private void spawning()
    {
        for (int i = 0; i < 2; i++)//loop for amount of spawn
        {
            foreach (SpawnerBase spawner in spawners)//for evevry spawner that exists
            {
                GameObject spawned = spawner.Spawn(gameObject);//spawn game object
            }
        }
    }


}