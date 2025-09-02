using UnityEngine;
using System.Collections;

public class ProjectileShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 50f;
    public float fireRate = 0.25f;
    public Transform shootOrigin;
    public Camera Camera;

    [Tooltip("Rotation offset in degrees (local Euler angles).")]
    public Vector3 shootRotationOffset = Vector3.zero;

    [Header("Audio")]
    public AudioClip audioClip;
    private AudioSource shootSound;

    private float lastFireTime = 0f;

    [Header("Muzzle Flash")]
    public Light muzzleFlashLight;
    public float flashDuration = 0.05f;


    [Header("Overheat System")]
    public float heatPerShot = 0.1f;
    public float maxHeat = 1f;
    public float heatCooldownRate = 0.5f;
    public float overheatCooldownRate = 0.2f;
    public UnityEngine.UI.Image overheatBarUI;

    private float currentHeat = 0f;
    private bool isOverheated = false;

    private Animator animator;

    [Header("Aiming Settings")]
    public bool holdToAim = true; // if false, toggle aim mode
    public float aimFOV = 40f;
    public float normalFOV = 60f;
    public float aimTransitionSpeed = 5f;

    private bool isAiming = false;


    private void Start()
    {
        animator = GetComponent<Animator>();

        if (muzzleFlashLight != null)
        {
            muzzleFlashLight.enabled = false;
        }

        shootSound = GetComponent<AudioSource>();
        if (shootSound == null)
        {
            Debug.LogWarning("Missing AudioSource component on " + gameObject.name);
        }
    }

    void Update()
    {
        HandleAiming();

        float cooldownRate = isOverheated ? overheatCooldownRate : heatCooldownRate;
        currentHeat = Mathf.Max(0f, currentHeat - cooldownRate * Time.deltaTime);

        if (isOverheated && currentHeat <= 0f)
        {
            isOverheated = false;
        }

        if (overheatBarUI != null)
        {
            overheatBarUI.fillAmount = currentHeat / maxHeat;
        }

        if (Input.GetMouseButton(0) && Time.time >= lastFireTime + fireRate && !isOverheated && isAiming)
        {
            Shoot();
            lastFireTime = Time.time;

            currentHeat += heatPerShot;
            if (currentHeat >= maxHeat)
            {
                currentHeat = maxHeat;
                isOverheated = true;
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || shootOrigin == null || Camera == null)
        {
            Debug.LogWarning("Missing references on ProjectileShooter.");
            return;
        }

        if (shootSound != null && audioClip != null)
        {
            shootSound.PlayOneShot(audioClip);
        }

        if (muzzleFlashLight != null)
        {
            StartCoroutine(FlashMuzzleLight());
        }

        // Raycast from the center of the screen
        Ray ray = Camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        Vector3 targetPoint;

        // If we hit something, shoot toward that point
        if (Physics.Raycast(ray, out hit, 1000f))
        {
            targetPoint = hit.point;
        }
        else
        {
            // Otherwise, shoot far into the distance
            targetPoint = ray.origin + ray.direction * 1000f;
        }

        // Calculate direction from the shoot origin to the target
        Vector3 shootDirection = (targetPoint - shootOrigin.position).normalized;
        Quaternion rotation = Quaternion.LookRotation(shootDirection);
        rotation *= Quaternion.Euler(shootRotationOffset);

        GameObject bullet = Instantiate(bulletPrefab, shootOrigin.position, rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
        }
    }


    IEnumerator FlashMuzzleLight()
    {
        animator.SetBool("isShooting", true);


        muzzleFlashLight.enabled = true;
        yield return new WaitForSeconds(flashDuration);
        muzzleFlashLight.enabled = false;
        animator.SetBool("isShooting", false);

    }

    void HandleAiming()
    {
        if (holdToAim)
        {
            isAiming = Input.GetMouseButton(1);
        }
        else
        {
            if (Input.GetMouseButtonDown(1))
            {
                isAiming = !isAiming;
            }
        }

        if (Camera != null)
        {
            float targetFOV = isAiming ? aimFOV : normalFOV;
            Camera.fieldOfView = Mathf.Lerp(Camera.fieldOfView, targetFOV, Time.deltaTime * aimTransitionSpeed);
        }

        if (animator != null)
        {
            animator.SetBool("isAiming", isAiming);
        }
    }

}