using System.Collections.Generic;
using UnityEngine;

public class PlayerCombatTargeting : MonoBehaviour
{
    public float lockRange = 50f;
    public LineRenderer lineRenderer;
    public Camera mainCamera;
    public float orbitSpeed = 60f;
    public float rotationSpeed = 10f;  // Adjust this for smooth rotation around the target
    public float cameraDistance = 5f;  // Distance from target

    private List<Transform> visibleEnemies = new List<Transform>();
    private int currentTargetIndex = -1;
    private Transform currentTarget;
    private bool isLockedOn = false;

    private Vector3 offset;
    private MechaController player;

    void Start()
    {
        player = FindAnyObjectByType<MechaController>();

        if (!mainCamera)
            mainCamera = Camera.main;

        if (!lineRenderer)
            lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        FindVisibleEnemies();

        if (Input.GetKeyDown(KeyCode.Q))
        {
            CycleTarget();
        }

        if (currentTarget)
        {
            if (isLockedOn)
            {
                OrbitAroundTarget();
                FaceTarget();
            }

            UpdateLineRenderer();
        }
    }

    void FindVisibleEnemies()
    {
        visibleEnemies.Clear();
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            Vector3 viewportPos = mainCamera.WorldToViewportPoint(enemy.transform.position);
            bool isVisible = viewportPos.z > 0 &&
                             viewportPos.x > 0 && viewportPos.x < 1 &&
                             viewportPos.y > 0 && viewportPos.y < 1;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (isVisible && distance < lockRange)
                visibleEnemies.Add(enemy.transform);
        }

        visibleEnemies.Sort((a, b) =>
            Vector3.Distance(transform.position, a.position)
            .CompareTo(Vector3.Distance(transform.position, b.position)));
    }

    void CycleTarget()
    {
        player.canRotateCamera = false;
        if (visibleEnemies.Count == 0) return;

        currentTargetIndex = (currentTargetIndex + 1) % visibleEnemies.Count;
        currentTarget = visibleEnemies[currentTargetIndex];

        // Lock camera on the target
        isLockedOn = true;
        offset = transform.position - currentTarget.position;  // Store the offset from target
        Debug.Log($"Locked on: {currentTarget.name}");
    }

    void OrbitAroundTarget()
    {
        float input = Input.GetAxis("Horizontal"); // A/D or Left/Right Arrow
        if (Mathf.Abs(input) > 0.1f)
        {
            // Rotate around the target with smooth transition
            Quaternion rotation = Quaternion.Euler(0, input * orbitSpeed * Time.deltaTime, 0);
            offset = rotation * offset;  // Apply the rotation to the offset

            // Update camera position based on the new offset
            transform.position = currentTarget.position + offset;
        }
    }

    void FaceTarget()
    {
        Vector3 lookDir = currentTarget.position - transform.position;
        lookDir.y = 0f; // Keep it flat
        if (lookDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void UpdateLineRenderer()
    {
        if (currentTarget != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, transform.position + Vector3.up * 1.5f);
            lineRenderer.SetPosition(1, currentTarget.position + Vector3.up * 1.5f);
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }
}
