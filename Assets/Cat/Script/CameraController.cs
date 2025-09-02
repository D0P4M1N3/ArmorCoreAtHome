using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraController : MonoBehaviour
{
    private float speedH = 2.0f;
    private float speedV = 2.0f;
    private float axisX = 0.0f;
    private float axisY = 0.0f;

    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float distance = 5.0f;
    [SerializeField] private Vector3 camOffset = Vector3.zero; 
    [SerializeField] private Transform player;

    private Vector3 _pointA = Vector3.zero;
    private Vector3 _pointB = Vector3.zero;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        _pointA = player.position;

        axisX += speedH * Input.GetAxis("Mouse X");
        axisY -= speedV * Input.GetAxis("Mouse Y");
        axisY = Mathf.Clamp(axisY, -90.0f, 90.0f);
        transform.eulerAngles = new Vector3(axisY, axisX, 0.0f);

        _pointB = _pointA - transform.forward * distance;

        transform.position = _pointB + camOffset;



        if (Input.GetKey(KeyCode.LeftAlt) && Input.GetMouseButton(0))
        {
            ToggleMouse();
        }
    }

    void ToggleMouse()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}