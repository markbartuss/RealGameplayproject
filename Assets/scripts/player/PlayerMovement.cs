using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public InputActionReference move; // actions
    public InputActionReference jump;
    public InputActionReference sprint;
    public InputActionReference interact;

    public float moveSpeed = 5f; //player stats
    public float gravity = -10;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.15f;

    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity = Vector3.zero;


    private IInteractable currentInteractable; //interactables
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        interact.action.Enable();
        move.action.Enable();
        jump.action.Enable();
        sprint.action.Enable();
    }
    private void OnDisable()
    {
        interact.action.Disable();
        move.action.Disable();
        jump.action.Disable();
        sprint.action.Disable();
    }
    private void Update()
    {
        Move();
        Jump();


        if (interact.action.WasPressedThisFrame() && currentInteractable != null)// forgot to add null check so an error came every time i pressed interact button
        {
            currentInteractable.Interact();//this makes interact run
        }

    }
    private void Move()
    {
        Vector2 input = move.action.ReadValue<Vector2>();
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 moveDirection = Vector3.zero;
        moveDirection = forward * input.y + right * input.x;

        if (sprint.action.IsPressed())
        {
            moveSpeed = 8f;
        }
        else
        {
            moveSpeed = 5f;
        }

            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
    private void Jump()
    {
        //was using character controller isGrouned but for some reason it would always give a false so the player could not jump, had to use an alternative by raycasting.
        bool grounded = Physics.Raycast(transform.position,Vector3.down,groundCheckDistance + 1f,groundLayer); //raycast to check for the ground

        if (grounded)
        {
            if (velocity.y < 0f)
                velocity.y = -2f;//some downward force 

            if (jump.action.WasPressedThisFrame())
            {
                velocity.y = 8f;
            }
                
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);

    }
    
    private void OnTriggerEnter(Collider other)
    {
        currentInteractable = other.GetComponentInParent<IInteractable>();// sets current interactble to the collider the player is in
    }

    private void OnTriggerExit(Collider other)// when player leave sets it to null so there is no interactable
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();

        if (interactable == currentInteractable)
            currentInteractable = null;
    }
    
}