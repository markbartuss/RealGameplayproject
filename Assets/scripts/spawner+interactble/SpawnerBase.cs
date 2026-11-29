using UnityEngine;

public abstract class SpawnerBase : MonoBehaviour, ISpawner
{
    [SerializeField] protected GameObject prefab;

    public void SetPrefab(GameObject newPrefab)
    {
        prefab = newPrefab;
    }
    public virtual GameObject Spawn(GameObject caller)
    {
        return Instantiate(prefab);
    }

}
