using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public IEnumerator Shake(float durasi, float kekuatan)
    {
        Vector3 awal = transform.localPosition;

        float waktu = 0;

        while (waktu < durasi)
        {
            float x = Random.Range(-1f, 1f) * kekuatan;
            float y = Random.Range(-1f, 1f) * kekuatan;

            transform.localPosition = awal + new Vector3(x, y, 0);

            waktu += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = awal;
    }
}