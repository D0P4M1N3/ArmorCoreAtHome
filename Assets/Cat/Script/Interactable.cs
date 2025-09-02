using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class Interactable : MonoBehaviour
{
    private bool playerInRange = false;  

    [SerializeField] private Image imageUI_Normal; 
    [SerializeField] private Image imageUI_Pressed; 
    [SerializeField] private GameObject door; 

    private Door _doorComp; 

    void Start()
    {
        imageUI_Normal.gameObject.SetActive(true);
        imageUI_Pressed.gameObject.SetActive(false);

        _doorComp = door.GetComponent<Door>();

        if (_doorComp == null)
        {
            Debug.LogError("Door component not found on the assigned door GameObject!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerInRange)
        {
            imageUI_Normal.gameObject.SetActive(false);  
            imageUI_Pressed.gameObject.SetActive(true); 

            if (_doorComp != null)
            {
                _doorComp.buttonTrigger();
            }
        }
        else if (Input.GetKeyUp(KeyCode.E) && playerInRange)
        {
            imageUI_Normal.gameObject.SetActive(true);
            imageUI_Pressed.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
