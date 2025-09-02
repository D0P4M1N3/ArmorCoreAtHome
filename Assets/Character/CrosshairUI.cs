using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CrosshairUI : MonoBehaviour
{
    public Image crosshairImage;
    public float flickerDuration = 0.1f;

    private void Awake()
    {
        if (crosshairImage == null)
        {
            crosshairImage = GetComponent<Image>();
        }

        if (crosshairImage != null)
        {
            crosshairImage.enabled = false; // Start hidden
        }
    }

    public void Flicker()
    {
        if (crosshairImage != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlickerRoutine());
        }
    }

    private IEnumerator FlickerRoutine()
    {
        crosshairImage.enabled = true;
        yield return new WaitForSeconds(flickerDuration);
        crosshairImage.enabled = false;
    }
}
