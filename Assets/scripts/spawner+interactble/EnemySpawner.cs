using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : SpawnerBase
{
    [SerializeField] private Transform[] spawnPoints = new Transform[10];

    [SerializeField] private List<Transform> wayPoints = new List<Transform>();

    public override GameObject Spawn(GameObject caller)
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);//gets a random number within range of spwan points

        Transform spawnPoint = spawnPoints[randomIndex];//sets spawnpoint to the position of the place where random number is 

        GameObject enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);//spawns the object/ instatiates it

        StateMachine stateMachine = enemy.GetComponent<StateMachine>();//gets the enemy state machine

        if (stateMachine != null)
        {
            stateMachine.SetWaypoints(wayPoints);//set the waypoints that is in statemachine to the waypoints i can set on this
        }

        return enemy;
    }
}