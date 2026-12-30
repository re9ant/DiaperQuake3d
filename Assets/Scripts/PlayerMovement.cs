
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private Transform holdPoint;

    private float moveSpeed = 8f;
    private float jumpHeight = 2f;
    private float gravity = -14.81f;

    [SerializeField] private float mouseSensitivity = 0.5f;

    [SerializeField] private Vector3 shakeAmount = new Vector3(0.02f, 0f, 0.01f);
    [SerializeField] private float shakeSpeed = 15f;

    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackUpwardForce = 3f;
    [SerializeField] private float knockbackDamping = 8f;

    private float confusionDuration = 2f;

    [SerializeField] private float grabRange = 4f;
    [SerializeField] private float throwForce = 15f;
    [SerializeField] private LayerMask itemsMask;

    private CharacterController controller;
    private PlayerControls playerControls;

    private Vector2 moveInput;
    private float verticalVelocity;
    private float pitch;

    private Vector3 knockbackVelocity;

    private float confusionTimer;
    private bool IsConfused => confusionTimer > 0f;

    private float shakeTimer;
    private Vector3 initialCameraPosition;

    private Rigidbody heldObject;
    private bool IsHoldingObject => heldObject != null;

    private void Awake()
    {
        playerControls = new PlayerControls();
        controller = GetComponent<CharacterController>();

        initialCameraPosition = cam.localPosition;
    }

    private void Start()
    {
        GameManager.Instance.OnGameStart += OnGameStart;
        GameManager.Instance.OnGameOver += OnGameEnd;
    }

    private void OnGameStart()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerControls.Player.Enable();

        playerControls.Player.Jump.performed += OnJump;
        //playerControls.Player.Grab.started += OnGrabStarted;
        //playerControls.Player.Grab.canceled += OnGrabCanceled;
    }

    private void OnGameEnd()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        playerControls.Player.Jump.performed -= OnJump;
        //playerControls.Player.Grab.started -= OnGrabStarted;
        //playerControls.Player.Grab.canceled -= OnGrabCanceled;

        playerControls.Player.Disable();
    }

    private void Update()
    {
        if(!GameManager.Instance.GameStarted)
            return;
        if (GameManager.Instance.IsGameOver)
            return;

        HandleTimers();
        HandleLook();
        HandleMovement();
        HandleCameraShake();
        
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if(IsHoldingObject)
                ReleaseObject(cam.forward);
            else
                OnGrabStarted();
        }
    }

    private void FixedUpdate()
    {
        HandleObjectHolding();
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
            mouseDelta *= -1f;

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
            moveInput *= -1f;

        Vector3 move = transform.right * moveInput.x
                     + transform.forward * moveInput.y;

        move = Vector3.ClampMagnitude(move, 1f);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        knockbackVelocity = Vector3.MoveTowards(
            knockbackVelocity,
            Vector3.zero,
            knockbackDamping * Time.deltaTime
        );

        Vector3 finalVelocity = move * moveSpeed
                              + knockbackVelocity
                              + Vector3.up * verticalVelocity;

        controller.Move(finalVelocity * Time.deltaTime);
    }

    private void HandleCameraShake()
    {
        if (controller.isGrounded && moveInput.magnitude > 0.1f)
        {
            shakeTimer += Time.deltaTime * shakeSpeed;

            float x = Mathf.Sin(shakeTimer) * shakeAmount.x;
            float y = Mathf.Sin(shakeTimer * 2f) * shakeAmount.y;
            float z = Mathf.Cos(shakeTimer) * shakeAmount.z;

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
        Vector3 direction = transform.position - hitSourcePosition;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = -transform.forward;

        direction.Normalize();

        knockbackVelocity = direction * knockbackForce
                          + Vector3.up * knockbackUpwardForce;

        confusionTimer = confusionDuration;
    }

    private void OnGrabStarted()
    {
        if (heldObject != null)
            return;

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, grabRange, itemsMask))
        {
            Rigidbody rb = hit.rigidbody;

            if (rb == null)
                return;

            heldObject = rb;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.None;

            rb.transform.SetParent(holdPoint, false);
            rb.transform.localPosition = Vector3.zero;
            rb.transform.localRotation = Quaternion.identity;
        }
    }

    private void HandleObjectHolding()
    {
        // Object follows holdPoint automatically through parenting.
    }

    private void ReleaseObject(Vector3 throwDirection)
    {
        if (heldObject == null)
            return;

        Rigidbody rb = heldObject;

        rb.transform.SetParent(null);

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.AddForce(throwDirection.normalized * throwForce, ForceMode.Impulse);

        heldObject = null;
    }
    private void OnJump(InputAction.CallbackContext context)
    {
        if (controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
