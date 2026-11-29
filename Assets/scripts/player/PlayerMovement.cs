using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]

public class PlayerMovement : MonoBehaviour //composition
{

    public InputActionReference move; // actions
    public InputActionReference jump;
    public InputActionReference sprint;

    public float moveSpeed = 5f; //player stats
    public float gravity = -10;

    [SerializeField] private LayerMask groundLayer;//ground checking
    [SerializeField] private float groundCheck = 0.15f;
    private CharacterController controller;
    private Vector3 velocity = Vector3.zero;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();     
    }

    private void OnEnable()
    {

        move.action.Enable();
        jump.action.Enable();
        sprint.action.Enable();
    }

    private void OnDisable()
    {

        move.action.Disable();
        jump.action.Disable();
        sprint.action.Disable();
    }

    private void Update()
    {
        Move();
        Jump();
    }
    private void Move()
    {
        Vector2 input = move.action.ReadValue<Vector2>();
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = forward * input.y + right * input.x;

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
        bool grounded = Physics.Raycast(transform.position,Vector3.down,groundCheck + 1f,groundLayer); //raycast to check for the ground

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
    
    
}