using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FishAI : MonoBehaviour
{
    [Header("Movement")]
    public float swimSpeed = 2f;
    public float fleeSpeed = 4f;
    public float smoothTurn = 3f;

    [Header("Detection")]
    public float detectDistance = 3f;

    [Header("Area")]
    public float minX = -20f;
    public float maxX = 20f;
    public float minY = -5f;
    public float maxY = 5f;

    [Header("Idle")]
    public float idleChance = 0.2f;

    private Transform shark;
    private SpriteRenderer sr;

    private Vector2 currentDir;
    private Vector2 targetDir;

    private float directionTimer;
    private float idleTimer;

    private bool isIdle = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            shark = player.transform;

        PickRandomDirection();
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // 🦈 kalau hiu dekat → panic
        if (shark != null)
        {
            float dist = Vector2.Distance(transform.position, shark.position);

            if (dist < detectDistance)
            {
                FleeFromShark(dt);
            }
            else
            {
                SwimBehaviour(dt);
            }
        }
        else
        {
            SwimBehaviour(dt);
        }

        ClampArea();
        UpdateFlip();
    }

    // =========================
    // NORMAL SWIM
    // =========================

    void SwimBehaviour(float dt)
    {
        // 💤 idle random
        if (isIdle)
        {
            idleTimer -= dt;

            if (idleTimer <= 0)
            {
                isIdle = false;
                PickRandomDirection();
            }

            return;
        }

        directionTimer -= dt;

        if (directionTimer <= 0)
        {
            // chance idle
            if (Random.value < idleChance)
            {
                isIdle = true;
                idleTimer = Random.Range(1f, 2f);
                return;
            }

            PickRandomDirection();
        }

        // smooth movement
        currentDir = Vector2.Lerp(currentDir, targetDir, smoothTurn * dt);

        // 🌊 wave movement
        Vector2 wave = new Vector2(
            0,
            Mathf.Sin(Time.time * 3f) * 0.2f
        );

        transform.position += (Vector3)((currentDir + wave) * swimSpeed * dt);
    }

    // =========================
    // PANIC
    // =========================

    void FleeFromShark(float dt)
    {
        Vector2 fleeDir = (transform.position - shark.position).normalized;

        // zigzag panic
        fleeDir.y += Mathf.Sin(Time.time * 20f) * 0.5f;

        currentDir = Vector2.Lerp(currentDir, fleeDir, smoothTurn * dt);

        transform.position += (Vector3)(currentDir * fleeSpeed * dt);
    }

    // =========================
    // RANDOM DIRECTION
    // =========================

    void PickRandomDirection()
    {
        targetDir = new Vector2(
            Random.Range(-1f, 1f),
            Random.Range(-0.5f, 0.5f)
        ).normalized;

        directionTimer = Random.Range(2f, 4f);
    }

    // =========================
    // LIMIT AREA
    // =========================

    void ClampArea()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }

    // =========================
    // SPRITE FLIP
    // =========================

    void UpdateFlip()
    {
        if (sr == null) return;

        if (currentDir.x > 0)
            sr.flipX = true;
        else if (currentDir.x < 0)
            sr.flipX = false;
    }
}