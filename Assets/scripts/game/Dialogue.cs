using TMPro;
using UnityEngine;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private GameObject dialogue;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text nameText;

    public void ShowDialogue(string npcName, string line)
    {
        dialogue.SetActive(true);
        nameText.text =npcName;
        dialogueText.text = line;
    }

    public void HideDialogue()
    {
        dialogue.SetActive(false);
    }
}
