using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float turnRate = 10f;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;
    public Vector3 groundCheckOffset = new Vector3(0, -0.1f, 0); // Offset below the player

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;
    [SerializeField] private bool isGrounded;
    private bool wasGrounded; // Track previous grounded state

    [Header("Run Particle System")]
    [SerializeField] private ParticleSystem runParticleSystem; // Reference to the run particle system
    [SerializeField] private ParticleSystem jumpParticleSystem; // Reference to the jump particle system
    [SerializeField] private ParticleSystem landParticleSystem; // Reference to the land particle system

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Ground Check using OverlapSphere
        Vector3 groundCheckPosition = transform.position + groundCheckOffset;
        isGrounded = Physics.OverlapSphere(groundCheckPosition, groundCheckRadius, groundLayer).Length > 0;

        // Play landing particle effect if the player just landed
        if (!wasGrounded && isGrounded)
        {
            landParticleSystem.Play();
        }

        // Update the previous grounded state
        wasGrounded = isGrounded;

        // Movement Input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontal, 0, vertical).normalized * moveSpeed;

        // Movement Logic
        if (movement.magnitude > 0)
        {
            // Move the character
            transform.Translate(movement * Time.deltaTime, Space.World);

            // Smooth rotation towards movement direction
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnRate * Time.deltaTime);

            // Play run particle if on the ground and moving
            if (isGrounded && !runParticleSystem.isPlaying)
            {
                runParticleSystem.Play(); // Start particles when moving on the ground
            }
            else if (!isGrounded && runParticleSystem.isPlaying)
            {
                runParticleSystem.Stop(); // Stop particles if not moving
            }
        }
        else
        {
            // Stop the run particle if not moving
            if (runParticleSystem.isPlaying)
            {
                runParticleSystem.Stop(); // Stop particles if not moving
            }
        }

        // Update Animator for Run
        if (isGrounded)
        {
            animator.SetBool("isRunning", movement.magnitude > 0);
        }
        else
        {
            animator.SetBool("isRunning", false); // Prevent run animation during jump
        }

        // Jump Logic
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger("Jump");
            jumpParticleSystem.Play();
        }

        // Update Animator for Grounded State
        animator.SetBool("isGrounded", isGrounded);
    }

    void OnDrawGizmosSelected()
    {
        // Visualize the OverlapSphere
        Gizmos.color = Color.green;
        Vector3 startPosition = transform.position + groundCheckOffset;
        Gizmos.DrawWireSphere(startPosition, groundCheckRadius);
    }
}
