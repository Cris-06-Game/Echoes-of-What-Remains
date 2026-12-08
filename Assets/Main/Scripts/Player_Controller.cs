using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]

public class Player_Controller : MonoBehaviour
{
    #region Variables
    [Header("Stats")]
    [SerializeField] private float WalkSpeed = 5.5f;
    [SerializeField] private float RunningSpeed = 9.0f;

    [SerializeField] private float JumpForce = 8.0f;
    [SerializeField] private float Gravity = 20.0f;

    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90.0f;

    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private CharacterController characterController;

    private InputAction moveInput;
    private InputAction runInput;
    private InputAction jumpInput;
    private InputAction lookInput;

    [Header("Debug")]
    [SerializeField] private float currentMoveSpeed = 0f;
    [SerializeField] private Vector3 moveDirection = Vector3.zero;
    [SerializeField] private float lookAngle = 0f;
    [SerializeField] private bool jumped = false;

    [Header("Logs")]
    [SerializeField] private bool wasMoving = false;
    [SerializeField] private bool wasRunning = false;
    [SerializeField] private bool jumpRequested = false;
    #endregion

    #region Void Start
    private void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Sprint");
        jumpInput = InputSystem.actions.FindAction("Jump");
        lookInput = InputSystem.actions.FindAction("Look");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMoveSpeed = WalkSpeed;

        jumpInput.started += Jumped;
    }
    #endregion

    #region Void Update
    private void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 lookVector = lookInput.ReadValue<Vector2>();

        if (!characterController.isGrounded)
            jumped = false;

        currentMoveSpeed = runInput.IsPressed() ? RunningSpeed : WalkSpeed;

        HandleMovement(moveVector);
        HandleLooking(lookVector);
    }
    #endregion

    #region Movement
    private void HandleMovement(Vector2 moveVector)
    {
        // Check if player is moving
        bool isMoving = moveVector.sqrMagnitude > 0.01f;

        // Check if player is sprinting
        bool isSprinting = isMoving && runInput.IsPressed();

        // Update player states
        CheckMovementState(isMoving);
        CheckSprintState(isSprinting);

        // Set movement speed
        currentMoveSpeed = isSprinting ? RunningSpeed : WalkSpeed;

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(
            moveVector.y * currentMoveSpeed,
            moveVector.x * currentMoveSpeed
        );

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);

        // Handle jumping
        moveDirection.y = oldY;

        if (jumpRequested && characterController.isGrounded)
        {
            moveDirection.y = JumpForce;
            jumpRequested = false;

            Debug.Log("Jump");
        }

        // Apply gravity
        if (!characterController.isGrounded)
        {
            moveDirection.y -= Gravity * Time.deltaTime;
        }
        else if (moveDirection.y < 0)
        {
            moveDirection.y = -2f;
        }

        // Apply movement
        characterController.Move(moveDirection * Time.deltaTime);
    }
    #endregion

    #region Looking
    private void HandleLooking(Vector2 mouseDelta)
    {
        lookAngle += -mouseDelta.y * LookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle, -LookAngleLimit, LookAngleLimit);

        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * LookSensitivity, 0);
    }
    #endregion

    #region Jump
    private void Jumped(InputAction.CallbackContext _)
    {
        if (characterController.isGrounded)
        {
            jumpRequested = true;
        }
    }
    #endregion

    #region Debug Logs
    private void CheckMovementState(bool isMoving)
    {
        if (isMoving != wasMoving)
        {
            if (isMoving)
            {
                Debug.Log("Player Moving");
            }
            else
            {
                Debug.Log("Player Stopped");
            }

            wasMoving = isMoving;
        }
    }

    private void CheckSprintState(bool isSprinting)
    {
        if (isSprinting != wasRunning)
        {
            if (isSprinting)
            {
                Debug.Log("Player is Sprinting");
            }
            else
            {
                Debug.Log("Player Stopped Sprinting");
            }

            wasRunning = isSprinting;
        }
    }
    #endregion
}