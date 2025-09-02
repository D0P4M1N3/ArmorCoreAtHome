using UnityEngine;

public class TopDownCamera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target; // The character to follow

    [Header("Camera Settings")]
    public float height = 10f; // Height above the target
    public float followSpeed = 5f; // Speed at which the camera follows the target
    public Vector3 offset = Vector3.zero; // Optional additional offset

    [Header("FOV Settings")]
    public float minFOV = 30f; // Minimum FOV
    public float maxFOV = 60f; // Maximum FOV
    public float scrollSpeed = 10f; // Speed of FOV adjustment

    private Camera cameraComponent;
    private Vector3 desiredPosition;

    void Start()
    {
        cameraComponent = GetComponent<Camera>();
        if (cameraComponent == null)
        {
            Debug.LogError("Camera component not found on this GameObject.");
        }
    }

    void LateUpdate()
    {
        if (target == null || cameraComponent == null) return;

        // Calculate the target position for the camera
        desiredPosition = new Vector3(target.position.x, target.position.y + height, target.position.z) + offset;

        // Smoothly move the camera to the target position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Adjust the FOV using the mouse scroll wheel
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0f)
        {
            cameraComponent.fieldOfView -= scrollInput * scrollSpeed;
            cameraComponent.fieldOfView = Mathf.Clamp(cameraComponent.fieldOfView, minFOV, maxFOV);
        }
    }
}
