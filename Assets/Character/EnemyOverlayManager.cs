using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnemyOverlayManager : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject overlayPrefab; // A UI Image prefab
    public Canvas canvas; // Your UI canvas
    public float detectionRange = 30f; // Max range to display overlay

    private Dictionary<GameObject, GameObject> overlayDict = new Dictionary<GameObject, GameObject>();

    void Update()
    {
        GameObject[] enemies = FindObjectsOfType<GameObject>();

        foreach (GameObject enemy in enemies)
        {
            if (enemy.layer == LayerMask.NameToLayer("Enemy"))
            {
                float distance = Vector3.Distance(mainCamera.transform.position, enemy.transform.position);

                if (distance > detectionRange)
                {
                    // Out of range – remove overlay if exists
                    if (overlayDict.ContainsKey(enemy))
                    {
                        Destroy(overlayDict[enemy]);
                        overlayDict.Remove(enemy);
                    }
                    continue;
                }

                Vector3 screenPos = mainCamera.WorldToScreenPoint(enemy.transform.position);

                // Check if enemy is in front of camera and within screen bounds
                bool onScreen = screenPos.z > 0 &&
                                screenPos.x > 0 && screenPos.x < Screen.width &&
                                screenPos.y > 0 && screenPos.y < Screen.height;

                if (onScreen)
                {
                    if (!overlayDict.ContainsKey(enemy))
                    {
                        GameObject overlay = Instantiate(overlayPrefab, canvas.transform);
                        overlayDict[enemy] = overlay;
                    }

                    overlayDict[enemy].transform.position = screenPos;
                }
                else
                {
                    if (overlayDict.ContainsKey(enemy))
                    {
                        Destroy(overlayDict[enemy]);
                        overlayDict.Remove(enemy);
                    }
                }
            }
        }

        // Clean up overlays for destroyed enemies
        List<GameObject> destroyedEnemies = new List<GameObject>();
        foreach (var kvp in overlayDict)
        {
            if (kvp.Key == null)
                destroyedEnemies.Add(kvp.Key);
        }
        foreach (var dead in destroyedEnemies)
        {
            Destroy(overlayDict[dead]);
            overlayDict.Remove(dead);
        }
    }
}
