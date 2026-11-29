using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour, IInteractable
{
    public GameObject Object;
    private Queue<string> dialogueLines = new Queue<string>(); // creates an empty queue , makes use of queues for dialogue

    [SerializeField] private Dialogue dialogue;
    [SerializeField] private string npcName = "fred :";

    private void Start()
    {
        dialogueLines.Enqueue("hello player"); // adds a new item to the back of the queu
        dialogueLines.Enqueue("here is my shop to sell items");
    }

    public void Interact()//interact taken from the interface
    {
        if (dialogueLines.Count == 0) // checks if there is any left in queue
        {
            dialogue.HideDialogue();

            Debug.Log("interacted");

            Object.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        string line = dialogueLines.Dequeue(); // deques the item at front of queue
        dialogue.ShowDialogue(npcName, line); // the returned item stores in line

    }

    public void exitInteract()
    {
        Object.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SellCube()
    {
        if (GameManager.Instance.Cubes < 1) // if player has more than 1 cube
        {
            return;
        }

        GameManager.Instance.Cubes -= 1; // -1 cubes 
        GameManager.Instance.Gold += 3;//+3 gold 
    }

}
