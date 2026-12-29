
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cam;

    private CharacterController controller;
    private PlayerControls playerControls;

    private float moveSpeed = 5f;
    private float jumpHeight = 2f;
    private float gravity = -9.81f;

    [SerializeField] private float mouseSensitivity = 0.5f;
    [SerializeField] private Vector3 shakeAmmount = new Vector3(0.02f, 0.0f, 0.01f);
    [SerializeField] private float shakeSpeed = 15f;
    private float shakeTimer;
    private Vector3 initialCameraPosition;

    private Vector2 moveInput;
    private float verticalVelocity;
    private float pitch;

    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackUpwardForce = 3f;
    [SerializeField] private float knockbackDamping = 8f;
    [SerializeField] private float confusionDuration = 2f;

    private Vector3 knockbackVelocity;

    private float confusionTimer;

    private bool IsConfused => confusionTimer > 0f;

    private void Awake()
    {
        playerControls = new PlayerControls();
        controller = GetComponent<CharacterController>();

        initialCameraPosition = cam.localPosition;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        playerControls.Player.Enable();
        playerControls.Player.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        playerControls.Player.Jump.performed -= OnJump;
        playerControls.Player.Disable();
    }

    private void Update()
    {
        HandleTimers();
        HandleLook();
        HandleMovement();
        HandleCameraShake();
    }

    private void HandleTimers()
    {
        if (confusionTimer > 0f)
        {
            confusionTimer -= Time.deltaTime;
        }
    }

    private void HandleLook()
    {
        Vector2 mouseDelta = playerControls.Player.Look.ReadValue<Vector2>();

        if (IsConfused)
        {
            mouseDelta *= -1f;
        }

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        moveInput = playerControls.Player.Move.ReadValue<Vector2>();

        if (IsConfused)
        {
            moveInput *= -1f;
        }

        Vector3 move = transform.right * moveInput.x
                     + transform.forward * moveInput.y;

        move = Vector3.ClampMagnitude(move, 1f);

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        knockbackVelocity = Vector3.MoveTowards(
            knockbackVelocity,
            Vector3.zero,
            knockbackDamping * Time.deltaTime
        );

        Vector3 finalVelocity = (move * moveSpeed)
                              + knockbackVelocity
                              + Vector3.up * verticalVelocity;

        controller.Move(finalVelocity * Time.deltaTime);
    }

    private void HandleCameraShake()
    {
        if (controller.isGrounded && moveInput.magnitude > 0.1f)
        {
            shakeTimer += Time.deltaTime * shakeSpeed;

            float x = Mathf.Sin(shakeTimer) * shakeAmmount.x;
            float y = Mathf.Sin(shakeTimer * 2f) * shakeAmmount.y;
            float z = Mathf.Cos(shakeTimer) * shakeAmmount.z;

            cam.localPosition = initialCameraPosition + new Vector3(x, y, z);
        }
        else
        {
            shakeTimer = 0f;
            cam.localPosition = initialCameraPosition;
        }
    }

    public void TakeHit(Vector3 hitSourcePosition)
    {
        Vector3 knockbackDirection = transform.position - hitSourcePosition;

        knockbackDirection.y = 0f;

        if (knockbackDirection.sqrMagnitude < 0.001f)
        {
            knockbackDirection = -transform.forward;
        }

        knockbackDirection.Normalize();

        knockbackVelocity = knockbackDirection * knockbackForce
                          + Vector3.up * knockbackUpwardForce;

        confusionTimer = confusionDuration;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
