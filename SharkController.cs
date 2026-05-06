using UnityEngine;

public class SharkController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float dashMultiplier = 2f;
    public float smoothMove = 8f;

    [Header("Attack")]
    public float eatRange = 1.5f;
    public float attackDistance = 1f;

    [Header("Dash")]
    public float dashDuration = 0.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Vector2 moveInput;

    private bool isDashing = false;
    private float dashTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // 🎮 INPUT
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        moveInput = moveInput.normalized;

        // 🦈 FLIP
        if (moveInput.x > 0)
            sr.flipX = false;
        else if (moveInput.x < 0)
            sr.flipX = true;

        // 🍖 ATTACK
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BiteAttack();
        }
    }

    void FixedUpdate()
    {
        float currentSpeed = moveSpeed;

        // 🚀 DASH
        if (isDashing)
        {
            currentSpeed *= dashMultiplier;

            dashTimer -= Time.fixedDeltaTime;

            if (dashTimer <= 0)
            {
                isDashing = false;
            }
        }

        Vector2 targetVelocity = moveInput * currentSpeed;

        rb.velocity = Vector2.Lerp(
            rb.velocity,
            targetVelocity,
            smoothMove * Time.fixedDeltaTime
        );
    }

    // =========================
    // BITE ATTACK
    // =========================

    void BiteAttack()
    {
        isDashing = true;
        dashTimer = dashDuration;

        Vector2 attackPos;

        if (sr.flipX)
            attackPos = (Vector2)transform.position + Vector2.left * attackDistance;
        else
            attackPos = (Vector2)transform.position + Vector2.right * attackDistance;

        Collider2D[] targets = Physics2D.OverlapCircleAll(
            attackPos,
            eatRange
        );

        foreach (Collider2D target in targets)
        {
            if (target.CompareTag("Prey"))
            {
                Destroy(target.gameObject);

                Debug.Log("PREY DIMANGSA 🦈");

                break;
            }
        }
    }

    // =========================
    // GIZMOS
    // =========================

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector2 attackPos;

        SpriteRenderer render = GetComponent<SpriteRenderer>();

        if (render != null && render.flipX)
            attackPos = (Vector2)transform.position + Vector2.left * attackDistance;
        else
            attackPos = (Vector2)transform.position + Vector2.right * attackDistance;

        Gizmos.DrawWireSphere(
            attackPos,
            eatRange
        );
    }
}