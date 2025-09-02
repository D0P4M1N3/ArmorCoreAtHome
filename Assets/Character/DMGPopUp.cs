using TMPro;
using UnityEngine;

public class DMGPopUp : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private Vector3 RandomizeIntensity = new Vector3(0.5f, 0, 0);
    [SerializeField] private TextMeshPro text;

    private void Start()
    {
        text = GetComponent<TextMeshPro>();

        transform.localPosition += new Vector3(
            Random.Range(-RandomizeIntensity.x, RandomizeIntensity.x),
            Random.Range(-RandomizeIntensity.y, RandomizeIntensity.y),
            Random.Range(-RandomizeIntensity.z, RandomizeIntensity.z)
        );

        camera = FindAnyObjectByType<Camera>();

    }

    void LateUpdate()
    {
        if (camera != null)
        {
            // Make it face the camera
            transform.forward = camera.transform.forward;
        }
    }
}
