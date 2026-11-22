using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float playerGold;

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

    private void Start()
    {
        for (int i = 0; i < 1; i++)
        {
            foreach (SpawnerBase spawner in spawners)
            {
                GameObject spawned = spawner.Spawn(gameObject);
            }
        }
    }

}