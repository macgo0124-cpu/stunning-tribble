using UnityEngine;
using UnityEngine.InputSystem;

public class FPSCoreController : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;

    [Header("FOV")]
    public float hipFOV = 90f;
    public float adsFOV = 65f;
    public float fovSpeed = 10f;

    [Header("Sensitivity")]
    public float hipSensitivity = 2f;
    public float adsSensitivity = 1f;

    [Header("ADS")]
    [Range(0f, 1f)]
    public float adsBlend;

    [Header("Aim Assist (AGGRESSIVE)")]
    public LayerMask enemyMask;
    public float aimRange = 70f;
    public float assistStrength = 0.35f;

    Transform target;
    float xRot;

    void Update()
    {
        UpdateADSState();
        UpdateFOV();
        UpdateTarget();
        HandleLook();
    }

    // -------------------------
    // ADS INPUT
    // -------------------------
    void UpdateADSState()
    {
        bool ads =
            (Mouse.current != null && Mouse.current.rightButton.isPressed) ||
            (Gamepad.current != null && Gamepad.current.leftTrigger.isPressed);

        float target = ads ? 1f : 0f;
        adsBlend = Mathf.Lerp(adsBlend, target, Time.deltaTime * 10f);
    }

    // -------------------------
    // FOV SYSTEM
    // -------------------------
    void UpdateFOV()
    {
        float targetFOV = Mathf.Lerp(hipFOV, adsFOV, adsBlend);

        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            Time.deltaTime * fovSpeed
        );
    }

    // -------------------------
    // TARGET ACQUISITION (more permissive)
    // -------------------------
    void UpdateTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, aimRange, enemyMask);

        Transform best = null;
        float bestAngle = 10f; // 🔥 más agresivo (antes 4)

        foreach (var h in hits)
        {
            Vector3 dir = (h.transform.position - playerCamera.transform.position).normalized;
            float angle = Vector3.Angle(playerCamera.transform.forward, dir);

            if (angle < bestAngle)
            {
                bestAngle = angle;
                best = h.transform;
            }
        }

        target = best;
    }

    // -------------------------
    // LOOK + AIM ASSIST
    // -------------------------
    void HandleLook()
    {
        Vector2 look = Mouse.current != null
            ? Mouse.current.delta.ReadValue()
            : Vector2.zero;

        float sens = Mathf.Lerp(hipSensitivity, adsSensitivity, adsBlend);

        float mouseX = look.x * sens * Time.deltaTime;
        float mouseY = look.y * sens * Time.deltaTime;

        // yaw
        transform.Rotate(Vector3.up * mouseX);

        // pitch
        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90f, 90f);

        Quaternion baseRot = Quaternion.Euler(xRot, 0f, 0f);
        Quaternion finalRot = transform.rotation * baseRot;

        // AIM ASSIST (AGGRESSIVE)
        if (target != null)
        {
            Vector3 aimDir = playerCamera.transform.forward;
            Vector3 assistDir = ApplyAimAssist(aimDir, target);

            float strength = assistStrength * (1f + adsBlend * 2.5f);

            Quaternion assistRot = Quaternion.LookRotation(assistDir);

            finalRot = Quaternion.Slerp(finalRot, assistRot, strength);
        }

        playerCamera.transform.rotation = finalRot;
    }

    // -------------------------
    // AIM ASSIST CORE (AGGRESSIVE)
    // -------------------------
    Vector3 ApplyAimAssist(Vector3 aimDir, Transform t)
    {
        Vector3 targetPoint = t.position + Vector3.up * 1.2f;
        Vector3 toTarget = (targetPoint - playerCamera.transform.position).normalized;

        float dot = Vector3.Dot(aimDir, toTarget);

        // 🔥 snap curve fuerte cerca del centro
        float snap = Mathf.InverseLerp(0.8f, 1f, dot);

        float strength = assistStrength * (1f + snap * 3.5f);

        return Vector3.Slerp(aimDir, toTarget, strength);
    }
}
