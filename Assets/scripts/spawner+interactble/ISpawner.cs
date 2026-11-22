using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public interface ISpawner
{
   GameObject Spawn(GameObject caller);
}

public abstract class SpawnerBase : MonoBehaviour, ISpawner
{
    [SerializeField] protected GameObject prefab;

    public virtual GameObject Spawn(GameObject caller)
    {
        return Instantiate(prefab);
    }

}

