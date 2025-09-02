using System.Collections;
using UnityEngine;

public class ChangeColors : MonoBehaviour
{
    [Header("Color Settings")]
    public Color hitColor = Color.red;
    public float colorDuration = 0.5f;

    private Renderer objRenderer;
    private Color originalColor;
    private Coroutine colorCoroutine;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            originalColor = objRenderer.material.color;
        }
        else
        {
            Debug.LogWarning("No Renderer found on " + gameObject.name);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (objRenderer == null) return;

        if (colorCoroutine != null)
        {
            StopCoroutine(colorCoroutine);
        }

        colorCoroutine = StartCoroutine(FlashColor());
    }

    IEnumerator FlashColor()
    {
        objRenderer.material.color = hitColor;
        yield return new WaitForSeconds(colorDuration);
        objRenderer.material.color = originalColor;
    }
}
