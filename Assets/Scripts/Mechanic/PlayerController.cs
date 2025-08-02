using Unity.VisualScripting;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    
    [SerializeField] public float speed = 15f;
    public float jumpingPower = 20f;
    public float multiplierSlash = 1f;
    public float slashCooldown = 1f;
    public float coyoteSecTime = 0.1f;
    public float delayedJumpTime = 0.1f;
    public mode currentMode = mode.normal;

    public enum mode
    {
        normal,
        stuckPogo,
        spectorKnight,
        // pingpongPhysics,
    }

    private bool isJumping = true;
    private bool isJumpPressed = false;
    private bool isJumpReleased = false;
    private bool isHeightCancel = false;
    private bool isGrounded = false;
    private bool slashable = false;
    private Vector2 slashForce;
    private Collider2D collidingObject;
    private Rigidbody2D rb;
    private timer cooldownSlash;
    private timer coyoteTime;
    private timer delayedJump;
    void Start()
    {
        cooldownSlash = new timer(slashCooldown);
        coyoteTime = new timer(coyoteSecTime);
        delayedJump = new timer(delayedJumpTime);

        rb = GetComponent<Rigidbody2D>();

        if (currentMode == mode.stuckPogo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }
    }

    // [System.Obsolete]
    void Update()
    {
        isJumpPressed = Input.GetKeyDown(KeyCode.Space);
        // isJumpReleased = 
        if (currentMode != mode.stuckPogo)
        {
            if (isJumpPressed)
            {
                if (isJumping)
                {
                    delayedJump.startTimer();
                }
                if (!coyoteTime.isCountingDown() && !isGrounded) isJumping = true;
                if (!isJumping && coyoteTime.isCountingDown())
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                    isJumping = true;
                }
                else if (!isJumping)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                    isJumping = true;
                }
            }
            else if (Input.GetKeyUp(KeyCode.Space) && !isHeightCancel)
            {
                isHeightCancel = true;
                rb.linearVelocityY = 0;
            }
        }
    }

    // [System.Obsolete]
    void FixedUpdate()
    {
        // FIXME: stuck in the wall
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        // Jumping
        // Spector knight
        if (slashable && collidingObject != null && Input.GetKeyDown(KeyCode.X) && !cooldownSlash.isCountingDown())
        {
            // Debug.Log(collidingObject);
            switch (currentMode)
            {
                case mode.spectorKnight:
                    Vector2 force = new Vector2(collidingObject.transform.position.x - rb.position.x, collidingObject.transform.position.y - rb.position.y);
                    slashForce = force;
                    cooldownSlash.startTimer();
                    break;
            }
        }
        if (cooldownSlash.isCountingDown())
        {
            rb.linearVelocity = slashForce  * multiplierSlash;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            switch (currentMode)
            {
                case mode.normal:
                    Debug.Log("Jump available");
                    isJumping = false;
                    isHeightCancel = false;

                    if (delayedJump.isCountingDown())
                    {
                        isJumping = true;
                        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                        delayedJump.resetTimer();
                    }
                    break;
                case mode.stuckPogo:
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                    break;
            }
        }
        // Debug.Log(collision.gameObject.tag);
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            if (!isJumping)
            {
                coyoteTime.startTimer();
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.CompareTag("latern"))
        {
            slashable = true;
            collidingObject = collision;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("latern"))
        {
            slashable = false;
            collidingObject = null;
        }
    }

}
