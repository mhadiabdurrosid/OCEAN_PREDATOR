using UnityEngine;

public class SeaweedSwayFinal : MonoBehaviour
{
    [Header("Wave Settings")]
    public float swayAmount = 8f;     // besar goyangan
    public float swaySpeed = 2f;      // kecepatan

    [Header("Flow Settings")]
    public float flowDirection = 1f;  // arah arus (1 kanan, -1 kiri)
    public float flowStrength = 0.5f; // pengaruh arus

    [Header("Random Variation")]
    public float randomOffset = 1f;   // biar ga seragam

    private float startRotation;
    private float offset;

    void Start()
    {
        // simpan rotasi awal
        startRotation = transform.localRotation.eulerAngles.z;

        // random biar tiap rumput beda
        offset = Random.Range(0f, 100f);

        swaySpeed += Random.Range(-0.5f, 0.5f);
        swayAmount += Random.Range(-2f, 2f);
    }

    void Update()
    {
        float time = Time.time + offset;

        // gerakan utama (sin wave)
        float sway = Mathf.Sin(time * swaySpeed) * swayAmount;

        // efek arus tambahan
        float flow = Mathf.Sin(time * (swaySpeed * 0.5f)) * swayAmount * flowStrength;

        float finalAngle = startRotation + sway + (flow * flowDirection);

        transform.localRotation = Quaternion.Euler(0, 0, finalAngle);
    }
}