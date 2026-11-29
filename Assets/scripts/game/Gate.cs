using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gate : MonoBehaviour, IInteractable
{

    public string sceneToLoad;

    public void Interact()
    {

        SceneManager.LoadScene(sceneToLoad);
    }

}
