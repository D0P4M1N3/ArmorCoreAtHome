using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAi : MonoBehaviour
{
    public Transform[] patrolPoints;
    public Transform player;
    public float speed = 10f;
    public float sprintSpeed = 18f;
    public float rotationSpeed = 2f;

    public float detectionRange = 30f;
    public float attackRange = 15f;
    public float shootCooldown = 2f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    private int currentPatrolIndex = 0;
    private float shootTimer = 0f;
    private Vector3 lastPosition;
    private Animator animator;

    private enum State { Patrolling, Chasing, Attacking }
    private State currentState = State.Patrolling;

    void Start()
    {
        animator = GetComponent<Animator>();
        lastPosition = transform.position;
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        shootTimer += Time.deltaTime;

        // State transitions
        if (distanceToPlayer <= attackRange)
            currentState = State.Attacking;
        else if (distanceToPlayer <= detectionRange)
            currentState = State.Chasing;
        else
            currentState = State.Patrolling;

        // State behaviors
        switch (currentState)
        {
            case State.Patrolling:
                Patrol();
                break;
            case State.Chasing:
                ChasePlayer();
                break;
            case State.Attacking:
                AttackPlayer();
                break;
        }

        UpdateAnimator();
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Transform target = patrolPoints[currentPatrolIndex];
        MoveTowards(target.position, speed);

        if (Vector3.Distance(transform.position, target.position) < 2f)
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void ChasePlayer()
    {
        MoveTowards(player.position, sprintSpeed);
    }

    void AttackPlayer()
    {
        FaceTarget(player.position);

        if (shootTimer >= shootCooldown)
        {
            Shoot();
            shootTimer = 0f;
        }

        MoveTowards(player.position, speed * 0.5f);
    }

    void MoveTowards(Vector3 targetPos, float moveSpeed)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        FaceTarget(targetPos);
    }

    void FaceTarget(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
    }

    void Shoot()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        }
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        float horizontal = Vector3.Dot(transform.right, velocity);
        float vertical = Vector3.Dot(transform.forward, velocity);
        float speedMagnitude = velocity.magnitude;

        animator.SetBool("isMoving", speedMagnitude > 0.1f);
        animator.SetBool("isFlying", true); 
        animator.SetBool("isSprint", currentState == State.Chasing);
        animator.SetBool("isStrafingLeft", horizontal < -0.1f);
        animator.SetBool("isStrafingRight", horizontal > 0.1f);

        lastPosition = transform.position;
    }
}
