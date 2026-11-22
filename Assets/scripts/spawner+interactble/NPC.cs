using UnityEngine;

public class NPC : MonoBehaviour, IInteractable
{
    public GameObject Object;
    public void Interact()//interact taken from the interface
    {
        Debug.Log("interacted");
        Object.SetActive(true);
        Time.timeScale = 0f;
    }

    public void exitInteract()
    {
        Object.SetActive(false);
        Time.timeScale = 1f;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
