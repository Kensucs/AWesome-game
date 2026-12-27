using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    private AudioSource playerAudio;

    public InputAction moveAction;
    public Vector2 moveInput;
    public InputAction fireAction;
    public InputAction sprintAction;
    public InputAction jumpAction;
    
    public float speed = 10.0f;
    public float sprintMultiplier = 1.5f;
    public float jumpForce = 20.0f;
    public float gravityMultiplier = 1.0f;
    
    private int maxHealthCount = 100;
    private int healthCount = 100;
    public int maxJumpCount = 1;
    public int jumpCount = 1;

    private bool isGrounded;
    private bool isSprinting;
    private bool isJump;


    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();

        playerRb.freezeRotation = true;//Freezes bean so it doesnt tip over

        moveAction.Enable();
        fireAction.Enable();
        sprintAction.Enable();
        jumpAction.Enable();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        isSprinting = sprintAction.IsPressed();

        if (jumpAction.WasPressedThisFrame() && jumpCount > 0)
        {
            isJump = true;
        }
    }

    void FixedUpdate()
    {
        //WASD
        float currentSpeed = isSprinting ? speed * sprintMultiplier : speed; //Checks if sprinting or not
        Vector3 moveDirection = new Vector3 (moveInput.x, 0, moveInput.y).normalized; //Gets the direction of the player movement
        playerRb.linearVelocity = new Vector3(moveDirection.x * currentSpeed, playerRb.linearVelocity.y, moveDirection.z * currentSpeed); //Actually moves the bean

        //Jump
        if (isJump && jumpCount != 0)
        {
            isJump = false;

            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            jumpCount -= 1;
            
        }
    } 

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpCount = maxJumpCount;
        }
    }
}
