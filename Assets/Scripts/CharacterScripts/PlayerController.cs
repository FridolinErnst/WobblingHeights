using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform visualModel;

    [Header("Lean")]
    [SerializeField] private float maxLeanAngle = 45f;
    [SerializeField] private float leanSpeed = 10f;

    [SerializeField] private float upwardForce = 5f;
    private Rigidbody rb;

    private Vector2 moveInput;
    private Quaternion visualStartRotation;
    private bool grounded = true;



    [Header("Jump Charge")]
    [SerializeField] private float minJumpForce = 5f;
    [SerializeField] private float maxJumpForce = 20f;
    [SerializeField] private float chargeTime = 1f;

    private float currentCharge;
    private bool chargingJump;
    private void Awake()
    {
        visualStartRotation = visualModel.localRotation;
        rb = GetComponent<Rigidbody>();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void Update()
    {
        UpdateLean();

        if (chargingJump)
        {
            currentCharge += Time.deltaTime * chargeTime;
            currentCharge = Mathf.Clamp01(currentCharge);
        }
    }

    private void UpdateLean()
    {
        Vector3 targetEuler = Vector3.zero;

        // W/S
        targetEuler.x = moveInput.y * maxLeanAngle;

        // A/D
        targetEuler.z = -moveInput.x * maxLeanAngle;

        Quaternion targetRotation =
            visualStartRotation *
            Quaternion.Euler(targetEuler);

        visualModel.localRotation = Quaternion.Slerp(
            visualModel.localRotation,
            targetRotation,
            Time.deltaTime * leanSpeed
        );
    }
    private void Jump()
    {
        grounded = false;

        // Get visual lean
        Vector3 euler = visualModel.localEulerAngles;

        // Convert 0..360 into -180..180
        float leanX = NormalizeAngle(euler.x);
        float leanZ = NormalizeAngle(euler.z);

        Vector3 direction = new Vector3(
            -leanZ / maxLeanAngle,
            0,
            leanX / maxLeanAngle
        );

        direction = Vector3.ClampMagnitude(direction, 1f);

        float jumpStrength = Mathf.Lerp(
        minJumpForce,
        maxJumpForce,
        currentCharge
        );
        Vector3 velocity = direction * jumpStrength + Vector3.up * (jumpStrength * 0.5f);

        rb.AddForce(velocity, ForceMode.VelocityChange);
    }

    private float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;

        return angle;
    }

    private void OnCollisionEnter(Collision collision)
    {
        grounded = true;

    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (!grounded)
            return;

        if (ctx.started)
        {
            chargingJump = true;
            currentCharge = 0f;
        }

        if (ctx.canceled)
        {
            chargingJump = false;
            Jump();
        }
    }
}