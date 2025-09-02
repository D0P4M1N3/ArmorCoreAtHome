using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
    [Tooltip("Time in seconds before the object is destroyed.")]
    public float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
