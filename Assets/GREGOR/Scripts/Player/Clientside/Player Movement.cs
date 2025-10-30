using System;
using PurrNet;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    // reference variables
    private Rigidbody rb;
    private Transform cameraTransform;
    
    private GroundChecker groundChecker;
    private Slide slide;
    private PlayerDeath playerDeath;

    // private InputManager inputManager;
    // private EnergyManager energyManager;

    // tuning variables
    [SerializeField] private float groundAcceleration;
    [SerializeField] private float airAcceleration;
    public float maxGroundSpeed;
    public float maxAirSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float groundDecelerationRate;
    [SerializeField] private float airDecelerationRate;

    [SerializeField] private float ballAcceleration;
    [SerializeField] private float ballMaxSpeed;
    [SerializeField] private float ballJumpForce;
    private Vector3 moveInput;

    void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        rb = GetComponent<Rigidbody>();
        groundChecker = GetComponent<GroundChecker>();
        slide = GetComponent<Slide>();
        playerDeath = GetComponent<PlayerDeath>();

        moveInput = Vector3.zero;
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();

        if (!isOwner) return;

        cameraTransform = ReferenceManager.GetInstance().cameraTransform;
        //cameraTransform.GetComponent<CameraLook>().playerTransform = transform;
        cameraTransform.position = transform.position += Vector3.up * .2f;
        cameraTransform.parent = transform;
    }

    void Update()
    {
        if (!isOwner) return;
        // RotatePlayer(inputManager.movementInput);

        // move the player forward in the direction they're facing
        // if(inputManager.movementInput.magnitude != 0f) Move();

        rb.useGravity = !groundChecker.isGrounded;
        if (slide.IsSliding()) return; // when we're sliding, slide will handle the deceleration & movement
        Move();
        Decelerate();
    }

    public Vector3 GetMovementDirection()
    {
        Vector3 cameraRotation = cameraTransform.rotation.eulerAngles;
        cameraRotation = new Vector3(0f, cameraRotation.y, 0f);
        return Vector3.ProjectOnPlane(Quaternion.Euler(cameraRotation) * moveInput, Vector3.up);
    }

    private void Move()
    {
        Vector3 movementDirection = GetMovementDirection();

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        // use either air or ground accel & max depending on if we're grounded
        float acceleration = groundChecker.isGrounded ? groundAcceleration : airAcceleration;
        float maxSpeed = groundChecker.isGrounded ? maxGroundSpeed : maxAirSpeed;
        if (GetComponent<PlayerDeath>().playerState.value == PlayerDeath.PlayerState.Ball) // if we're a ball, use the ball values
        {
            acceleration = ballAcceleration;
            maxSpeed = ballMaxSpeed;
        }

        // this line is the same regardless, isn't that beautiful?
        if (Vector3.Dot(horizontalVelocity, movementDirection) <= maxSpeed)
        {
            rb.AddForce(movementDirection * acceleration, ForceMode.Force);
        }
    }

    private void Decelerate()
    {
        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        float decelerationRate = groundChecker.isGrounded ? groundDecelerationRate : airDecelerationRate;
        rb.AddForce(horizontalVelocity.normalized * -1f * Mathf.Min(decelerationRate, horizontalVelocity.magnitude), ForceMode.Force);
    }

    /**
     * input handlers
     */

    // basically returns the movement direction of the player
    public void UpdateMoveInput(Vector2 rawInput)
    {
        if (!isOwner) return;
        moveInput = new Vector3(rawInput.x, 0f, rawInput.y);
        // Debug.Log("MoveInput: " + moveInput);
        Move();
    }

    public void Jump(bool active)
    {
        if (!isOwner) return;
        if (!groundChecker.isGrounded) return;
        if (!active) return;
        // neutralize any downwards velocity we had
        rb.AddForce(Vector3.up * (GetComponent<PlayerDeath>().playerState.value
            == PlayerDeath.PlayerState.Ball ? ballJumpForce : jumpForce) + Vector3.up * Mathf.Max(0f, rb.linearVelocity.y * -1f), ForceMode.VelocityChange);
    }
}