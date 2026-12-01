using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class FPS_Movement_Script : MonoBehaviour
{
    [SerializeField] private InputActionReference move, look, jump, run;
    [SerializeField] private Transform camera;
    [SerializeField] private Transform cameraOrientation;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float speed, jumpForce, runSpeed, mouseSensitivity;
    private Rigidbody rb;
    private Vector2 movementDirection;
    private bool isRunning, isJumping;
    private float cameraIncline;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        look.action.Enable();
        jump.action.Enable();
        run.action.Enable();
        Cursor.lockState = CursorLockMode.Locked; //MI CURSOR, NOOOOOOOOO, VUELVE POR FAVOR, VUELVEEEEEEEEE
    }

    private void OnDisable()
    {
        move.action.Disable();
        look.action.Disable();
        jump.action.Disable();
        run.action.Disable();
        Cursor.lockState = CursorLockMode.None; //MI NIÑO, HAS VUELTOOOOO
    }

    private void Update()
    {
        movementDirection = move.action.ReadValue<Vector2>();
        isRunning = run.action.IsPressed();

        if (jump.action.WasPressedThisFrame())
        {
            isJumping = true;
        }

        Vector2 mouse = look.action.ReadValue<Vector2>();
        cameraOrientation.Rotate(0f, mouse.x * mouseSensitivity, 0f); //movimiento de la camara en x

        cameraIncline -= mouse.y * mouseSensitivity;
        cameraIncline = Mathf.Clamp(cameraIncline, -80f, 80f);

        camera.localRotation = Quaternion.Euler(cameraIncline, 0f, 0f);
    }

    private void FixedUpdate()
    {
        Vector3 direction = cameraOrientation.right * movementDirection.x + cameraOrientation.forward * movementDirection.y;

        direction = Vector3.ClampMagnitude(direction, 1f);

        float movementSpeed = isRunning ? runSpeed : speed;
        Vector3 movementDirectionAndSpeed = direction * movementSpeed;

        rb.AddForce(movementDirectionAndSpeed, ForceMode.VelocityChange);

        if (isJumping && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }
        isJumping = false;
    }

    private bool IsGrounded()
    {
        Vector3 groundCheck = rb.position + Vector3.down * 0.95f;

        return rb.linearVelocity.y <= 0.1f && Physics.CheckSphere(groundCheck, 0.12f, groundLayer);
    }
}