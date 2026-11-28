using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    
    public void Interact()//interact taken from the interface
    {
        Debug.Log("interacted");
        GameManager.Instance.Cubes += 2;
        Destroy(this.gameObject);
    }
}
