using System;
using System.Collections.Generic;
using FlaxEngine;

namespace MEPROJECT;

/// <summary>
/// playerController Script.
/// </summary>
public class playerController : Script
{
    /// <inheritdoc/>
    /// 

    [Serialize] public float walkingSpeed = 250.0f;
    [Serialize] public float runningSpeed = 500.0f;
    [Serialize] public float sprintingSpeed = 800.0f;
    [Serialize] public Camera camera; //assign in editor
    [Serialize] public float rotationSpeed = 5.0f; // For character rotation
    [Serialize] public float gravity = 918; // Gravity value
    [Serialize] public float Fallgravity = 2500; // Gravity value
    [Serialize] public float jumpStrength = 250f; // Jump strength
    [Serialize] public float jumpApexTime = 0.4f; // Time to reach the apex of the jump

    public CharacterController characterController; //reference the controller
    public bool shouldStrafe = false; //whether the character should strafe or rotate to face movement direction


    private Vector3 movement = Vector3.Zero; //change this instead of rawdoggin transform.position so we can normalize the movement vector and not have the bug where diagonal movement is faster
    private float yVelocity = 0f; // Vertical velocity for gravity and jumping
    private float speed = 500.0f;
    private bool isWalking = false;

    public override void OnStart()
    {
        // Here you can add code that needs to be called when script is created, just before the first game update
        characterController = Actor.As<CharacterController>(); //safety measure to ensure we have a character controller
        speed = runningSpeed;
    }

    /// <inheritdoc/>
    public override void OnEnable()
    {
        // Here you can add code that needs to be called when script is enabled (eg. register for events)
    }

    /// <inheritdoc/>
    public override void OnDisable()
    {
        // Here you can add code that needs to be called when script is disabled (eg. unregister from events)
    }

    /// <inheritdoc/>
    public override void OnUpdate()
    {
        // Here you can add code that needs to be called every frame
        HandleMovement();
        HandleRotation();
        HandleGravity();
        HandleActions();
    }

    public void HandleMovement()
    {
        movement = Vector3.Zero;

        if (Input.GetKey(KeyboardKeys.W))
            movement += Vector3.Forward;
        if (Input.GetKey(KeyboardKeys.S))
            movement += Vector3.Backward;
        if (Input.GetKey(KeyboardKeys.A))
            movement += Vector3.Left;
        if (Input.GetKey(KeyboardKeys.D))
            movement += Vector3.Right;

        if (movement.Length > 0)
        {
            // Transform input to camera space ONCE
            movement = camera.Transform.TransformDirection(movement);
            movement.Y = 0;
            movement = Vector3.Normalize(movement);
        }

        characterController.Move(movement * Time.DeltaTime * speed);
    }

    public void HandleRotation()
    {
        if (!shouldStrafe && movement.Length > 0)
        {
            // movement is ALREADY in world space - use it directly!
            // REMOVE this line: Vector3 worldMovement = camera.Transform.TransformDirection(movement);

            Vector3 worldMovement = movement; // Use the already-transformed movement

            if (worldMovement.Length > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(worldMovement, Vector3.Up);
                Actor.Orientation = Quaternion.Lerp(Actor.Orientation, targetRotation,
                    rotationSpeed * Time.DeltaTime);
            }
        }
    }

    public void HandleGravity()
    {
        Debug.Log(yVelocity);
        if(yVelocity >= -250)
        {
            yVelocity -= gravity * Time.DeltaTime;
        }
        else
        {
            yVelocity -= Fallgravity * Time.DeltaTime;
        }
        
        characterController.Move(new Vector3(0, yVelocity, 0) * Time.DeltaTime);

        if (characterController.IsGrounded)
        {
            yVelocity = -250; // Reset vertical velocity when grounded
        }
    }

    public void HandleActions()
    {
        //jumping
        if (Input.GetKey(KeyboardKeys.Spacebar))
        {
            if(characterController.IsGrounded)
            {
               yVelocity = 2 * jumpStrength / jumpApexTime; // Apply jump strength to vertical velocity
               gravity = yVelocity / jumpApexTime; // Recalculate gravity based on jump apex time
            }
           
            
        }

        //sprinting
        if(Input.GetKey(KeyboardKeys.Shift))
        {
            speed = sprintingSpeed;
            isWalking = false;
        }
        else
        {
            //walking
            if (Input.GetKeyDown(KeyboardKeys.Control))
            {
                isWalking = !isWalking;
                speed = walkingSpeed;
            }
            else
            {
                if (!isWalking)
                {
                    speed = runningSpeed;
                }
                
            }
        }

        

    }
}

