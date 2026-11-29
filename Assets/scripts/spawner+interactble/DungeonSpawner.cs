using System.Collections.Generic;
using UnityEngine;

public class DungeonSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject chestPrefab;

    public Transform[] enemySpawnPoints;
    public Transform[] chestSpawnPoints;

    public List<Transform> enemyWaypoints;
}
