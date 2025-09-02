using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct LayerHighlight
{
    public string layerName;
    public Material highlightMaterial;
}

public class SphereCastColorChange : MonoBehaviour
{
    [SerializeField] private float sphereCastRadius = 5f;
    [SerializeField] private float sphereCastDistance = 10f;
    [SerializeField] private float colorChangeDuration = 1f;
    [SerializeField] private float cooldownDuration = 3f;
    [SerializeField] private LayerHighlight[] layerHighlights; // Array for layers and their highlight materials

    private bool showGizmos = false;
    private float lastCastTime = -Mathf.Infinity;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && Time.time >= lastCastTime + cooldownDuration)
        {
            PerformSphereCast();
            lastCastTime = Time.time;
            showGizmos = true;
        }

        if (Input.GetKeyUp(KeyCode.Tab))
        {
            showGizmos = false;
        }
    }

    private void PerformSphereCast()
    {
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, sphereCastRadius, transform.forward, sphereCastDistance);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider != null)
            {
                string layerName = LayerMask.LayerToName(hit.collider.gameObject.layer);
                Material highlightMaterial = GetHighlightMaterial(layerName);

                if (highlightMaterial != null)
                {
                    Renderer renderer = hit.collider.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        StartCoroutine(ChangeColorTemporarily(renderer, highlightMaterial));
                    }
                }
            }
        }
    }

    private Material GetHighlightMaterial(string layerName)
    {
        foreach (var item in layerHighlights)
        {
            if (item.layerName == layerName)
            {
                return item.highlightMaterial;
            }
        }
        return null;
    }

    private IEnumerator ChangeColorTemporarily(Renderer renderer, Material highlightMaterial)
    {
        Material originalMaterial = renderer.material;
        renderer.material = new Material(highlightMaterial); // Apply correct highlight material

        yield return new WaitForSeconds(colorChangeDuration);

        renderer.material = originalMaterial;
    }

    private void OnDrawGizmos()
    {
        if (showGizmos)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, sphereCastRadius);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * sphereCastDistance);
        }
    }
}
