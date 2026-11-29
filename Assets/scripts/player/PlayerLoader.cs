using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLoader : MonoBehaviour
{
    private static PlayerLoader instance;

    private CharacterController controller;

    private bool real;// if its no the real one it wont work

    private void Awake()
    {
        if (instance != null && instance != this)// instanceiate this at i want only 1 player to remain and be between scenes to keep data
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        real = true;

        DontDestroyOnLoad(gameObject);

        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        if (!real) return;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    { 
        if (!real) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        PlayerMovement movement = GetComponent<PlayerMovement>();
        PlayerInteraction interaction = GetComponent<PlayerInteraction>();
        //enables all actions when the player switches scenes without it they wont be enabled
        movement.move.action.Enable();
        movement.jump.action.Enable();
        movement.sprint.action.Enable();
        interaction.interact.action.Enable();

        PlayerSpawn spawnPoint = FindAnyObjectByType<PlayerSpawn>();//looks for an object with PlayerSpawn script
        if (spawnPoint == null)
        {
            return;
        }

        controller.enabled = false;// controller is not enables
        transform.position = spawnPoint.transform.position;// spawn the player at postion of spawn point
        transform.rotation = spawnPoint.transform.rotation;// players rotation
        controller.enabled = true; // controller get enables
    }
}
