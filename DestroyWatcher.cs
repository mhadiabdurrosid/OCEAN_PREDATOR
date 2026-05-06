using UnityEngine;
using System;

public class DestroyWatcher : MonoBehaviour
{
    public Action onDestroyed;

    void OnDestroy()
    {
        onDestroyed?.Invoke();
    }
}