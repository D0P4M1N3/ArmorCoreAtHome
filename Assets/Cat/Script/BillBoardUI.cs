using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillBoardUI : MonoBehaviour
{
    [SerializeField] private Camera m_Camera;
    [SerializeField] private GameObject _CanvasUI;
    [SerializeField] private Vector3 _Offset;

    // Start is called before the first frame update
    void Start()
    {
        m_Camera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        _CanvasUI.transform.position = transform.position + _Offset;
        _CanvasUI.transform.rotation = m_Camera.transform.rotation;

    }
}
