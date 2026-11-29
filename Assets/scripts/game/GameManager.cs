using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float Gold;
    private int cubes;

    public int Cubes
    {
        get => cubes;
        set => cubes = Mathf.Max(0, value);// so cubes cant be negative
    }

    [SerializeField] private List<SpawnerBase> spawners = new List<SpawnerBase>();

    private GameObject spawnerHolder;
    private void Awake() //singleton 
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
        spawnerSet();
        
    }
    private void spawnerSet()
    {

        if (spawnerHolder != null)
        {
            Destroy(spawnerHolder);// destroys prevous spawners
        }

        spawners.Clear();//clears the list of spawners every new scene so it doesnt do it more times

        DungeonSpawner set = FindAnyObjectByType<DungeonSpawner>();//finds object thst have Dungeonspwaner script on them 

        if (set == null)
        {
            return; // if dungeonSpawner doesnt exit no errors will occur
        }

        spawnerHolder = new GameObject(); // creates empt game object to hold spawners

        EnemySpawner enemySpawner = spawnerHolder.AddComponent<EnemySpawner>();//add enemyspawner component to game obect
        enemySpawner.SetPrefab(set.enemyPrefab); // give enemy spawner its own prefab
        enemySpawner.Set(set.enemySpawnPoints, set.enemyWaypoints);// gives the enemy its spawn points and waypoints
        ChestSpawner chestSpawner = spawnerHolder.AddComponent<ChestSpawner>();
        chestSpawner.SetPrefab(set.chestPrefab);
        chestSpawner.Set(set.chestSpawnPoints);

        spawners.Add(enemySpawner);// add these to the list
        spawners.Add(chestSpawner);
        spawning(spawnerHolder);//using spawning method with spawnerHolder as it caller
    }
    private void spawning(GameObject caller) // //polymorhism calls the spawn, but each spawn executes the actual objects implemenatiion
    {
        for (int i = 0; i < 2; i++)//loop for amount of spawn
        {
            foreach (SpawnerBase spawner in spawners)//for evevry spawner that exists
            {
                GameObject spawned = spawner.Spawn(caller);//spawn game object
            }
        }
    }

}