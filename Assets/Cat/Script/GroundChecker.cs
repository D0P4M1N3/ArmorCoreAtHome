using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GroundChecker : MonoBehaviour
{
    [SerializeField] private float checkRadius = .5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool _isGrounded;

    public bool IsGrounded => _isGrounded;
    public LayerMask GroundLayerMask => groundLayer;

    private void FixedUpdate()
    {
        _isGrounded = Physics.CheckSphere(transform.position, checkRadius, groundLayer);

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, checkRadius);
    }
}
