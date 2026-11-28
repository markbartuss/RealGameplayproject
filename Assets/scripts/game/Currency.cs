using TMPro;
using UnityEngine;

public class Currency : MonoBehaviour
{
    [SerializeField] private TMP_Text cubeText;
    [SerializeField] private TMP_Text goldText;

    private void Update()
    {
        cubeText.text= "Cubes: " + GameManager.Instance.Cubes;
        goldText.text = "Gold: " + GameManager.Instance.Gold;
    }
}
