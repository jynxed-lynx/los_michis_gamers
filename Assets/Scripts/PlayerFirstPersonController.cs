using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFirstPersonController : MonoBehaviour
{
    [Header("Movement & Look")]
    public float moveSpeed = 300f;
    public float airMoveSpeed = 350f;
    public Transform playerCamera;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 80f;

    [Header("Charge Jump & Glide (Scaled for Map)")]
    public float maxChargeTime = 1.2f;       // Seconds to reach full charge
    public float minJumpForce = 150f;        // Tap-space hop
    public float maxJumpForce = 450f;        // Full-charge launch
    public float groundGravity = 300f;       // Normal downward pull
    public float glideGravity = 45f;         // Low gravity while descending (slow glide)
    public float maxGlideFallSpeed = -80f;   // Caps downward glide speed

    [Header("Camera Crouch on Charge")]
    public float standingCameraY = 0.6f;     // Local Y height when standing
    public float crouchedCameraY = -0.35f;   // Local Y height at full crouch

    private CharacterController controller;
    private float verticalRotation = 0f;
    private float verticalVelocity = 0f;
    private float currentCharge = 0f;
    private bool isCharging = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerCamera != null)
        {
            standingCameraY = playerCamera.localPosition.y;
        }
    }

    void Update()
    {
        HandleMouseLook();
        HandleChargeJumpAndMovement();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    void HandleChargeJumpAndMovement()
    {
        // 1. Charge Jump Logic (only while grounded)
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -5f;
            }

            if (Input.GetKey(KeyCode.Space))
            {
                isCharging = true;
                currentCharge = Mathf.Clamp(currentCharge + Time.deltaTime, 0f, maxChargeTime);
            }
            else if (isCharging && Input.GetKeyUp(KeyCode.Space))
            {
                float chargeRatio = currentCharge / maxChargeTime;
                verticalVelocity = Mathf.Lerp(minJumpForce, maxJumpForce, chargeRatio);
                currentCharge = 0f;
                isCharging = false;
            }
        }
        else
        {
            // Reset charge if you walk off a ledge while holding Space
            isCharging = false;
            currentCharge = 0f;
        }

        // 2. Smoothly lower camera toward ground while charging, return smoothly when released
        if (playerCamera != null)
        {
            float chargePercent = currentCharge / maxChargeTime;
            float targetCamY = Mathf.Lerp(standingCameraY, crouchedCameraY, chargePercent);
            Vector3 camPos = playerCamera.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, targetCamY, Time.deltaTime * 10f);
            playerCamera.localPosition = camPos;
        }

        // 3. Apply Gravity (normal rise, slow glide descent)
        if (!controller.isGrounded)
        {
            if (verticalVelocity > 0f)
            {
                // Rising upward
                verticalVelocity -= groundGravity * Time.deltaTime;
            }
            else
            {
                // Descending: slow pigeon glide
                verticalVelocity -= glideGravity * Time.deltaTime;
                verticalVelocity = Mathf.Max(verticalVelocity, maxGlideFallSpeed);
            }
        }

        // 4. Ground & Air WASD Steering
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        float activeSpeed = controller.isGrounded ? moveSpeed : airMoveSpeed;

        Vector3 horizontalMove = (transform.right * moveX + transform.forward * moveZ);
        if (horizontalMove.magnitude > 1f)
        {
            horizontalMove.Normalize();
        }
        horizontalMove *= activeSpeed;

        Vector3 finalMove = horizontalMove;
        finalMove.y = verticalVelocity;

        controller.Move(finalMove * Time.deltaTime);
    }
}