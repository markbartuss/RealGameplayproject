using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : SpawnerBase
{

    [SerializeField] private Transform[] spawnPoints = new Transform[5];

    private List<Transform> randomise;
    private int spawn = 0;

    private void Awake()
    {
        randomise = new List<Transform>(spawnPoints); // create a list that uses spawn points as its refrence

        for (int i = randomise.Count - 1; i > 0; i--) //randomise the spawn points
        {
            int random = Random.Range(0, i + 1); // works by taking the last number and swapping it with one of the other numbers 

            Transform temp = randomise[i]; // a temp = randomise 
            randomise[i] = randomise[random]; // the temp get set to a random from the list 
            randomise[random] = temp; // then a random get set to equal the temp 
        }
    }

    public override GameObject Spawn(GameObject caller)
    {
        Transform spawnPoint = randomise[spawn];
        spawn++;

        GameObject chest = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);//spawns the object 

        return chest;
    }

}
// The chest can spawn at the same locations need to fix!