using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse")]
    public float mouseSensitivity = 100f;
    public Transform cameraPivot;

    [Header("Animator")]
    public Animator animator;

    private CharacterController controller;
    private float yVelocity;
    private float xRotation;
    private UIManager ui;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        ui = Object.FindFirstObjectByType<UIManager>();
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
        HandleJumpAndGravity();
        HandleAnimations();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal"); //[cite: 3]
        float z = Input.GetAxis("Vertical"); //[cite: 3]

        Vector3 move = transform.right * x + transform.forward * z; //[cite: 3]

        bool isRunning = Input.GetKey(KeyCode.LeftControl) && move.magnitude > 0.1f; //[cite: 3]
        float speed = isRunning ? runSpeed : walkSpeed; //[cite: 3]

        if (ui != null)
        {
            // NEW: Tell the UI if we are running or not
            ui.isRunning = isRunning;

            // Running costs 2% endurance per second
            if (isRunning) //[cite: 3]
                ui.UseEndurance(2f * Time.deltaTime); //[cite: 3]
        }

        controller.Move(move * speed * Time.deltaTime); //[cite: 3]
    }

    void HandleJumpAndGravity()
    {
        bool grounded = Physics.Raycast(
            transform.position + Vector3.up * 0.1f,
            Vector3.down,
            0.3f
        );

        if (grounded && yVelocity < 0)
            yVelocity = -2f;

        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            // Jump costs 3% endurance
            if (ui != null) ui.UseEndurance(3f);

            yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (animator != null)
                animator.SetTrigger("Jump");
        }

        yVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * yVelocity * Time.deltaTime);
    }

    void HandleAnimations()
    {
        if (animator == null) return;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        float movementAmount = Mathf.Abs(x) + Mathf.Abs(z);
        bool isRunning = Input.GetKey(KeyCode.LeftControl);

        animator.SetFloat("Speed", movementAmount);
        animator.SetBool("IsRunning", isRunning);
    }
}