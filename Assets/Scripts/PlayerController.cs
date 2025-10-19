using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float torqueAmount = 4f;
    [SerializeField] float jumpForce = 20f;
    [SerializeField] float boostSpeed = 90f;
    [SerializeField] float baseSpeed = 50f;
    [SerializeField] float dashForce = 25f;
    [SerializeField] SurfaceEffector2D[] surfaceEffectors;

    [Header("Gravity")]
    [SerializeField] float normalGravity = 3f;
    [SerializeField] float fastDropGravity = 15f;

    Rigidbody2D rigidbody2d;
    SurfaceEffector2D surfaceEffector2d;

    // Jump
    private int jumpCount = 0;
    private int maxJumps = 2;
    private bool isGrounded = false;

    // Flip detection
    private float totalRotation = 0f;
    private float lastAngle = 0f;

    // Cheat flags
    private bool isImmortal = false;
    private bool isFlyMode = false;

    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        surfaceEffector2d = FindAnyObjectByType<SurfaceEffector2D>();
        lastAngle = transform.eulerAngles.z;
        if (rigidbody2d == null) rigidbody2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        PlayerControl();
        ResponseToBoost();
        CheckRotationFlip();
        CheatKeys();
    }

    void ResponseToBoost()
    {
        foreach (var effector in surfaceEffectors)
        {
            if (Input.GetKey(KeyCode.UpArrow))
                effector.speed = boostSpeed;
            else
                effector.speed = baseSpeed;
        }
    }

    void PlayerControl()
    {
        // Rotation
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rigidbody2d.AddTorque(torqueAmount);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            rigidbody2d.AddTorque(-torqueAmount);
        }

        // Jump (double jump)
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            rigidbody2d.linearVelocity = new Vector2(rigidbody2d.linearVelocity.x, 0f);
            rigidbody2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpCount++;
        }

        // Dash
        if (Input.GetKeyDown(KeyCode.D))
        {
            rigidbody2d.AddForce(Vector2.right * dashForce, ForceMode2D.Impulse);
        }

        // Fast Drop (Shift + S)
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.S) && !isGrounded)
        {
            rigidbody2d.gravityScale = fastDropGravity;
        }

        if (isGrounded && !isFlyMode)
        {
            rigidbody2d.gravityScale = normalGravity;
        }
    }

    private void CheatKeys()
    {
        // Immortal toggle
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.I))
        {
            isImmortal = !isImmortal;
            Debug.Log("Immortal mode: " + (isImmortal ? "ON" : "OFF"));
        }

        // Warp to FinishLine
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.M))
        {
            Debug.Log("Cheat: Warp to FinishPoint");
            GameObject finishPoint = GameObject.FindGameObjectWithTag("FinishPoint");
            if (finishPoint != null)
            {
                transform.position = finishPoint.transform.position;
                rigidbody2d.linearVelocity = Vector2.zero;
            }
        }

        // Fly mode toggle
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.K))
        {
            isFlyMode = !isFlyMode;
            rigidbody2d.gravityScale = isFlyMode ? 0f : normalGravity;
            Debug.Log("Fly mode: " + (isFlyMode ? "ON" : "OFF"));
        }

        // Nếu đang fly mode → điều khiển bay
        if (isFlyMode)
        {
            float flySpeed = 12f;
            Vector2 move = new Vector2(
                Input.GetAxis("Horizontal"),
                Input.GetAxis("Vertical")
            );
            rigidbody2d.linearVelocity = move * flySpeed;
        }
    }

    private void CheckRotationFlip()
    {
        float currentAngle = transform.eulerAngles.z;
        float delta = Mathf.DeltaAngle(lastAngle, currentAngle);
        totalRotation += delta;
        lastAngle = currentAngle;

        if (Mathf.Abs(totalRotation) >= 360f)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(100);
            totalRotation = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            jumpCount = 0;
            isGrounded = true;
            if (GameManager.Instance != null) GameManager.Instance.SetGrounded(true);

            // reset flip
            totalRotation = 0f;
            lastAngle = transform.eulerAngles.z;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
            if (GameManager.Instance != null) GameManager.Instance.SetGrounded(false);
        }
    }

    // Public reset method called from GameManager
    public void ResetState()
    {
        jumpCount = 0;
        isGrounded = true;
        totalRotation = 0f;
        lastAngle = transform.eulerAngles.z;

        if (rigidbody2d == null) rigidbody2d = GetComponent<Rigidbody2D>();
        if (rigidbody2d != null)
        {
            rigidbody2d.linearVelocity = Vector2.zero;
            rigidbody2d.angularVelocity = 0f;
            rigidbody2d.gravityScale = normalGravity;
        }

        // reset cheat
        isImmortal = false;
        isFlyMode = false;
    }

    public bool IsImmortal()
    {
        return isImmortal;
    }
}
