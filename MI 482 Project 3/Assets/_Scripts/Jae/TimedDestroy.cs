using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    public float destroyTime = 1;

    void Start()
    {
        Invoke(nameof(DestroyThis), destroyTime);
    }

    void DestroyThis()
    {
        Destroy(gameObject);
    }
}
