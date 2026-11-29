using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public interface ISpawner//interfaces
{
   GameObject Spawn(GameObject caller);
}

