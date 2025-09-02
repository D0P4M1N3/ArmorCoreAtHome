using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    private bool isOpen = false; 
    private Quaternion closedRotation;
    private Quaternion openRotation;

    [SerializeField] private float rotationSpeed = 2f; 
    [SerializeField] private float openAngle = 120;
    [SerializeField] private float closeAngle = 0;

    void Start()
    {
        closedRotation = Quaternion.Euler(0, closeAngle, 0);
        openRotation = Quaternion.Euler(0, openAngle, 0);    
    }

    public void buttonTrigger()
    {
        isOpen = !isOpen;

        StopAllCoroutines();  
        StartCoroutine(RotateDoor());
    }

    private IEnumerator RotateDoor()
    {
        float timeElapsed = 0f;
        Quaternion startRotation = transform.rotation; 
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        while (timeElapsed < 1f)
        {
            // Lerp the rotation over time
            transform.rotation = Quaternion.Lerp(startRotation, targetRotation, timeElapsed);
            timeElapsed += Time.deltaTime * rotationSpeed; 
            yield return null;  
        }

        transform.rotation = targetRotation;
    }
}
