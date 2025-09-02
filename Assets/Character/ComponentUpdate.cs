using UnityEngine;

public class ComponentUpdate : MonoBehaviour
{
    [Header("Target Transform")]
    public Vector3 newLocalPosition;
    public Vector3 newLocalRotation; // in local Euler angles

    [Header("Toggle Input")]
    public KeyCode toggleKey = KeyCode.T;

    [Header("Transition Settings")]
    public float lerpSpeed = 2f;

    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;

    private Vector3 targetLocalPosition;
    private Quaternion targetLocalRotation;

    private bool usingNewValues = false;

    void Start()
    {
        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;

        targetLocalPosition = startLocalPosition;
        targetLocalRotation = startLocalRotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            usingNewValues = !usingNewValues;

            if (usingNewValues)
            {
                targetLocalPosition = newLocalPosition;
                targetLocalRotation = Quaternion.Euler(newLocalRotation);
            }
            else
            {
                targetLocalPosition = startLocalPosition;
                targetLocalRotation = startLocalRotation;
            }
        }

        // Interpolate local position and local rotation
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetLocalPosition, Time.deltaTime * lerpSpeed);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetLocalRotation, Time.deltaTime * lerpSpeed);
    }
}
