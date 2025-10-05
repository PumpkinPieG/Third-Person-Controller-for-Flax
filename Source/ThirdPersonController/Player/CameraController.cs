using System;
using System.Collections.Generic;
using FlaxEditor.Surface.Archetypes;
using FlaxEngine;

namespace Game;

/// <summary>
/// CameraController Script.
/// </summary>
public class CameraController : Script
{
    /// <inheritdoc/>
    /// 

    [Serialize] public Actor target; // The player
    [Serialize] public Camera camera; // Reference to the child camera
    [Serialize] public float followSpeed = 5f;
    [Serialize] public float cameraPivotHeight = 50f; // Height of the pivot point above the player
    [Serialize] public Vector3 cameraOffset = new Vector3(0, 113, -500); // Camera's local position from pivot

    [Serialize] public float mouseSensitivity = 1.0f;
    [Serialize] public Vector2 verticalClamp = new Vector2(-30, 70); // degrees

    public LayersMask defaultLayerMask;

    private float _currentXAngle = 0f;
    private float _currentYAngle = 0f;
    private Vector3 _currentCameraPosition;
    private float _collisionLerpProgress = 1f;

    public override void OnStart()
    {
        // Set camera's local position
        if (camera != null)
            camera.LocalPosition = cameraOffset; //change the camera distance and height

        Screen.CursorVisible = false;
        Screen.CursorLock = CursorLockMode.Locked;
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
        CameraFollowPlayer();
        CameraRotateAroundPlayer();
        HandleCameraCollision();
    }

    public void CameraFollowPlayer()
    {
        if (target == null) return;

        Vector3 elevatedTargetPosition = target.Position + new Vector3(0, cameraPivotHeight, 0); // Slightly above player
        // Pivot follows player (world position)
        Actor.Position = Vector3.Lerp(Actor.Position, elevatedTargetPosition, followSpeed * Time.DeltaTime);
    }

    public void CameraRotateAroundPlayer()
    {
        if (target == null) return;

        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Accumulate rotation
        _currentXAngle += mouseX * mouseSensitivity;
        _currentYAngle -= mouseY * mouseSensitivity; // Invert Y

        // Clamp vertical angle
        _currentYAngle = Mathf.Clamp(_currentYAngle, verticalClamp.X, verticalClamp.Y);

        // Create rotation quaternion
        Quaternion rotation = Quaternion.Euler(_currentYAngle, _currentXAngle, 0);

        // Apply rotation to pivot
        Actor.LocalOrientation = rotation;
    }

    private void HandleCameraCollision()
    {
        if (camera == null || target == null)
            return;

        // Desired camera position in world space
        Vector3 desiredCameraPos = Actor.Position + Actor.Transform.TransformDirection(cameraOffset);

        // Raycast from player (pivot) to desired camera position
        Vector3 direction = (desiredCameraPos - Actor.Position).Normalized;
        float distance = (desiredCameraPos - Actor.Position).Length;

        // Minimum allowed camera distance from pivot
        float minDistance = 50f; // Adjust as needed

        RayCastHit hitInfo;
        bool hit = Physics.RayCast(Actor.Position, direction, out hitInfo, distance, defaultLayerMask);

        Vector3 targetCameraPos = desiredCameraPos;
        if (hit)
        {
            float hitDistance = (hitInfo.Point - Actor.Position).Length;
            if (hitDistance > minDistance)
            {
                targetCameraPos = hitInfo.Point - direction * 10f;
            }
            else
            {
                targetCameraPos = Actor.Position + direction * minDistance;
            }
        }

        // Smooth only when moving closer due to collision
        float collisionSmoothSpeed = 10f; // Lower for more smoothing
        bool isColliding = (targetCameraPos - desiredCameraPos).Length < -1e-3f;

        if (isColliding)
        {
            // Reset progress if a new collision occurs
            if (_collisionLerpProgress >= 1f)
                _collisionLerpProgress = 0f;

            _collisionLerpProgress += collisionSmoothSpeed * Time.DeltaTime;
            _collisionLerpProgress = Mathf.Clamp(_collisionLerpProgress,0,1);

            camera.Position = Vector3.Lerp(camera.Position, targetCameraPos, _collisionLerpProgress);
        }
        else
        {
            _collisionLerpProgress = 1f;
            camera.Position = targetCameraPos;
        }
    }

}
