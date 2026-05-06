using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class JellyfishAI : MonoBehaviour
{
    [Header("Movement")]
    public float floatSpeed = 1.5f;
    public float driftSpeed = 0.8f;

    [Header("Wave")]
    public float waveHeight = 0.5f;
    public float waveFrequency = 2f;

    [Header("Area")]
    public float minX = -20f;
    public float maxX = 20f;
    public float minY = -5f;
    public float maxY = 5f;

    [Header("Pulse")]
    public float pulseScale = 0.08f;
    public float pulseSpeed = 3f;

    private Vector3 moveDir;
    private float driftTimer;

    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;

        PickDirection();
    }

    void Update()
    {
        float dt = Time.deltaTime;

        FloatMovement(dt);

        PulseAnimation();

        ClampArea();
    }

    // =========================
    // FLOAT MOVEMENT
    // =========================

    void FloatMovement(float dt)
    {
        driftTimer -= dt;

        if (driftTimer <= 0)
        {
            PickDirection();
        }

        // 🌊 gerakan naik turun natural
        Vector3 wave = new Vector3(
            Mathf.Sin(Time.time * waveFrequency) * 0.2f,
            Mathf.Cos(Time.time * waveFrequency) * waveHeight,
            0
        );

        transform.position += (moveDir * driftSpeed + wave) * dt;
    }

    // =========================
    // PULSE EFFECT
    // =========================

    void PulseAnimation()
    {
        float pulse = 1 + Mathf.Sin(Time.time * pulseSpeed) * pulseScale;

        transform.localScale = new Vector3(
            startScale.x * pulse,
            startScale.y * pulse,
            startScale.z
        );
    }

    // =========================
    // RANDOM DRIFT
    // =========================

    void PickDirection()
    {
        moveDir = new Vector3(
            Random.Range(-0.5f, 0.5f),
            Random.Range(0.2f, 1f),
            0
        ).normalized;

        driftTimer = Random.Range(2f, 5f);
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
}