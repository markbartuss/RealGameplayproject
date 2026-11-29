using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : SpawnerBase // inheritance
{
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private List<Transform> wayPoints = new List<Transform>();
    public void Set(Transform[] points, List<Transform> paths)
    {
        spawnPoints = points;
        wayPoints = paths;
    }
    public override GameObject Spawn(GameObject caller)
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);//gets a random number within range of spwan points
        Transform spawnPoint = spawnPoints[randomIndex];//sets spawnpoint to the position of the place where random number is 

        GameObject enemy = base.Spawn(caller);
        enemy.transform.position = spawnPoint.position;

        StateMachine stateMachine = enemy.GetComponent<StateMachine>();//gets the enemy state machine

        if (stateMachine != null)
        {
            stateMachine.SetWaypoints(wayPoints);//set the waypoints that is in statemachine to the waypoints i can set on this
        }

        return enemy;
    }
}