using UnityEngine;

public class MechaController : MonoBehaviour
{
    [Header("Audio Fade Settings")]
    public float maxVolume = 1f;
    public float fadeSpeed = 2f;

    private float targetVolume = 0f;

    public AudioSource audioSource;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 2f;
    public float jumpForce = 10f;
    public float rotateSpeed = 5f;
    public AudioClip thrusterSFX;

    [Header("Flying Settings")]
    public GameObject JetPack;
    public ParticleSystem thrusterLeft;
    public ParticleSystem thrusterRight;
    public float flySpeed = 7f;
    public float ascendSpeed = 5f;
    public float descendSpeed = 5f;

    [Header("Camera Settings")]
    public bool canRotateCamera = true;
    public Transform cameraTransform;
    public float mouseSensitivity = 3f;
    public float cameraDistance = 5f;
    public float cameraDistanceSprint = 7f;
    public float cameraHeight = 2f;

    [Header("Camera FOV Settings")]
    public float defaultFOV = 60f;
    public float sprintFOV = 75f;
    public float fovLerpSpeed = 5f;

    [Header("Ground Check")]
    public LayerMask groundLayer;

    [Header("Double Tap Settings")]
    public float doublePressTime = 0.3f;

    [Header("Tilt Settings")]
    public float tiltAngle = 15f;
    public float tiltSpeed = 5f;

    private Rigidbody rb;
    private Animator animator;

    private float lastSpacePressTime;
    private bool isFlying = false;
    private bool isGrounded = false;
    private bool isMoving = false;

    private float yaw = 0f;
    private float pitch = 15f;
    private float currentTiltZ = 0f;

    public float rotationLerpSpeed = 5f;
    private Quaternion targetRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        thrusterLeft.Stop();
        thrusterRight.Stop();

        // Assign thruster sound
        if (thrusterSFX != null && audioSource != null)
        {
            audioSource.clip = thrusterSFX;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
        }
    }


    void Update()
    {
        HandleInput();
        UpdateCamera();
        UpdateAnimations();
    }

    void HandleInput()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.1f, groundLayer);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Time.time - lastSpacePressTime < doublePressTime)
                ToggleFlyingMode();

            lastSpacePressTime = Time.time;
        }

        isMoving = Input.GetKey("w") || Input.GetKey("a") || Input.GetKey("s") || Input.GetKey("d");

        if (isFlying) HandleFlyingMovement();
        else HandleGroundMovement();

        if (!isFlying && Input.GetKeyDown(KeyCode.Space) && isGrounded)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        ApplyTilt();
    }

    void HandleGroundMovement()
    {
        Vector3 input = new Vector3(
            Input.GetKey("d") ? 1 : Input.GetKey("a") ? -1 : 0,
            0,
            Input.GetKey("w") ? 1 : Input.GetKey("s") ? -1 : 0
        ).normalized;

        Vector3 moveDirection = Quaternion.Euler(0, yaw, 0) * input;
        float speed = (Input.GetKey(KeyCode.LeftShift)) ? moveSpeed * sprintMultiplier : moveSpeed;

        rb.linearVelocity = new Vector3(moveDirection.x * speed, rb.linearVelocity.y, moveDirection.z * speed);
        rb.useGravity = true;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, yaw, 0), Time.deltaTime * rotateSpeed);
    }

    void HandleFlyingMovement()
    {
        Vector3 input = new Vector3(
            Input.GetKey("d") ? 1 : Input.GetKey("a") ? -1 : 0,
            0,
            Input.GetKey("w") ? 1 : Input.GetKey("s") ? -1 : 0
        ).normalized;

        Vector3 moveDirection = (cameraTransform.forward * input.z + cameraTransform.right * input.x).normalized;
        float speed = (Input.GetKey(KeyCode.LeftShift)) ? flySpeed * sprintMultiplier : flySpeed;

        float verticalVelocity = 0f;
        if (Input.GetKey(KeyCode.Space)) verticalVelocity = ascendSpeed;
        else if (Input.GetKey(KeyCode.LeftControl)) verticalVelocity = -descendSpeed;

        Vector3 flyVelocity = moveDirection * speed + Vector3.up * verticalVelocity;

        rb.linearVelocity = flyVelocity;
        rb.useGravity = false;

        Quaternion desiredRotation = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * rotateSpeed);
    }

    void ToggleFlyingMode()
    {
        isFlying = !isFlying;
        rb.useGravity = !isFlying;

        if (isFlying)
        {
            thrusterLeft.Play();
            thrusterRight.Play();
            targetRotation = Quaternion.Euler(-55f, 0f, 0f);
        }
        else
        {
            thrusterLeft.Stop();
            thrusterRight.Stop();
            targetRotation = Quaternion.Euler(-110f, 0f, 0f);
        }
    }

    void UpdateCamera()
    {
        if (canRotateCamera)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            yaw += mouseX;
            pitch = Mathf.Clamp(pitch - mouseY, -30f, 60f);
        }

        float camDist = Input.GetKey(KeyCode.LeftShift) ? cameraDistanceSprint : cameraDistance;
        Vector3 offset = Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, -camDist);
        Vector3 targetPos = transform.position + offset + Vector3.up * cameraHeight;

        cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPos, Time.deltaTime * 10f);
        cameraTransform.LookAt(transform.position + Vector3.up * cameraHeight);

        Camera cam = cameraTransform.GetComponent<Camera>();
        float targetFOV = Input.GetKey(KeyCode.LeftShift) && isMoving ? sprintFOV : defaultFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * fovLerpSpeed);
    }

    void ApplyTilt()
    {
        float targetZ = 0f;
        if (Input.GetKey("a") && !Input.GetKey("d")) targetZ = tiltAngle;
        else if (Input.GetKey("d") && !Input.GetKey("a")) targetZ = -tiltAngle;

        currentTiltZ = Mathf.Lerp(currentTiltZ, targetZ, Time.deltaTime * tiltSpeed);
        Quaternion targetTilt = Quaternion.Euler(0f, transform.eulerAngles.y, currentTiltZ);

        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetTilt, Time.deltaTime * tiltSpeed));
    }

    void UpdateAnimations()
    {
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        float velocityX = Mathf.Clamp(localVelocity.x / (isFlying ? flySpeed * sprintMultiplier : moveSpeed * sprintMultiplier), -1f, 1f);
        float velocityZ = Mathf.Clamp(localVelocity.z / (isFlying ? flySpeed * sprintMultiplier : moveSpeed * sprintMultiplier), -1f, 1f);

        animator.SetFloat("VelocityX", velocityX, 0.1f, Time.deltaTime);
        animator.SetFloat("VelocityZ", velocityZ, 0.1f, Time.deltaTime);
        animator.SetBool("isFlying", isFlying);

        // Determine target volume based on movement
        if (isFlying && isMoving)
        {
            targetVolume = maxVolume;
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            targetVolume = 0f;
        }

        // Smoothly interpolate volume
        audioSource.volume = Mathf.Lerp(audioSource.volume, targetVolume, Time.deltaTime * fadeSpeed);

        // Stop audio if volume is low enough
        if (audioSource.volume < 0.01f && audioSource.isPlaying)
            audioSource.Stop();
    }


}
