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
    [SerializeField] private GameObject databaseUI;
    [SerializeField] private GameObject scanUI;
    [SerializeField] private GameObject playerUI;
    [SerializeField] private GameObject FOVCone;

    private InputAction moveInput;
    private InputAction runInput;
    private InputAction jumpInput;
    private InputAction lookInput;
    private InputAction databaseInput;
    private InputAction scanInput;

    [Header("Debug")]
    [SerializeField] private float currentMoveSpeed = 0f;
    [SerializeField] private Vector3 moveDirection = Vector3.zero;
    [SerializeField] private float lookAngle = 0f;
    [SerializeField] public bool isScanUIOpen = false;
    [SerializeField] private bool isDatabaseUIOpen = false;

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
        databaseInput = InputSystem.actions.FindAction("PIE Database");
        scanInput = InputSystem.actions.FindAction("PIE Scan");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMoveSpeed = WalkSpeed;

        jumpInput.started += Jumped;

        databaseInput.started += ToggleDatabase;
        scanInput.started += ToggleScan;

        databaseUI.SetActive(false);
        scanUI.SetActive(false);
    }
    #endregion

    #region Void Update
    private void Update()
    {
        // Stop player movement and looking whilst using PIE
        if (isDatabaseUIOpen)
        {
            currentMoveSpeed = 0f;
            moveDirection = Vector3.zero;
            return;
        }

        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 lookVector = lookInput.ReadValue<Vector2>();

        currentMoveSpeed = runInput.IsPressed() ? RunningSpeed : WalkSpeed;

        HandleMovement(moveVector);
        HandleLooking(lookVector);

        FOVCone.SetActive(isScanUIOpen);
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
        if (!isDatabaseUIOpen && characterController.isGrounded)
        {
            jumpRequested = true;
        }
    }
    #endregion

    #region PIE Controls
    private void ToggleDatabase(InputAction.CallbackContext _)
    {
        TogglePIE(databaseUI);
        isDatabaseUIOpen = databaseUI.activeSelf;
    }

    private void ToggleScan(InputAction.CallbackContext _)
    {
        TogglePIE(scanUI);
        isScanUIOpen = scanUI.activeSelf;
    }

    private void TogglePIE(GameObject targetUI)
    {
        // If this UI is already open, close it and return to player HUD
        if (targetUI.activeSelf)
        {
            ClosePIE();
            jumpRequested = false;
        }
        else
        {
            // Close all UI first
            databaseUI.SetActive(false);
            scanUI.SetActive(false);
            playerUI.SetActive(false);

            // Open the selected menu
            targetUI.SetActive(true);

            // Unlock and show mouse if the Database UI is open
            if (targetUI == databaseUI)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            

            Debug.Log("PIE UI Opened");
        }
    }

    private void ClosePIE()
    {
        databaseUI.SetActive(false);
        scanUI.SetActive(false);
        playerUI.SetActive(true);

        // Lock and hide mouse
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Allow player movement again
        isDatabaseUIOpen = false;
        isScanUIOpen = false;
        jumpRequested = false;

        Debug.Log("PIE UI Closed");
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