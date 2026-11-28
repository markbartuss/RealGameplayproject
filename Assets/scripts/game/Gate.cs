using UnityEngine;
using UnityEngine.SceneManagement;

public class Gate : MonoBehaviour, IInteractable
{

    public string sceneToLoad;

    public void Interact()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
