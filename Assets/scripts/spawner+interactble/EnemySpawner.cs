using UnityEngine;

public class EnemySpawner : SpawnerBase
{
    [SerializeField] private Transform[] targetPoints = new Transform[10];

    public override GameObject Spawn(GameObject caller)// for spawning enemies
    {
        int randomIndex = Random.Range(0, targetPoints.Length);//get random location of 10 spawn points

        GameObject enemy = base.Spawn(caller);//spawns the enemy

        enemy.transform.position = targetPoints[randomIndex].position;//sets it to the location of random index 

        return enemy;
    }
}