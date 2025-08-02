using Unity.VisualScripting;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public timer cooldownSlash;
    public float speed = 6f;
    public float jumpingPower = 5f;
    public float multiplierSlash = 1f;
    public mode currentMode = mode.normal;

    public enum mode
    {
        normal,
        stuckPogo,
        spectorKnight,
        // pingpongPhysics,
    }

    private bool isJumping = true;
    private bool slashable = false;
    private Vector2 slashForce;
    private Collider2D collidingObject;
    private Rigidbody2D rb;
    void Start()
    {
        cooldownSlash = new timer(2);
        rb = GetComponent<Rigidbody2D>();

        if (currentMode == mode.stuckPogo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }
    }

    // [System.Obsolete]
    void Update()
    {
    }

    // [System.Obsolete]
    void FixedUpdate()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        if (currentMode != mode.stuckPogo)
        {
            if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                isJumping = true;
            }
        }
        // Spector knight
        if (slashable && collidingObject != null && Input.GetKeyDown(KeyCode.X) && !cooldownSlash.isCountingDown())
        {
            Debug.Log(collidingObject);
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
            switch (currentMode)
            {
                case mode.normal:
                    isJumping = false;
                    break;
                case mode.stuckPogo:
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                    break;
            }
        }
        Debug.Log(collision.gameObject.tag);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.tag);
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
