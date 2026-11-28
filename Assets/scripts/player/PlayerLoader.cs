using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLoader : MonoBehaviour
{
    private static PlayerLoader instance;

    private CharacterController controller;

    private bool real;

    private void Awake()
    {
        if (instance != null && instance != this)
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
        movement.move.action.Enable();
        movement.jump.action.Enable();
        movement.sprint.action.Enable();
        interaction.interact.action.Enable();

        PlayerSpawn spawnPoint = FindAnyObjectByType<PlayerSpawn>();

        if (spawnPoint == null)
        {
            return;
        }
        controller.enabled = false;

        transform.position = spawnPoint.transform.position;
        transform.rotation = spawnPoint.transform.rotation;

        controller.enabled = true;
    }
}
