using UnityEngine;

public class SniperAI : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public LayerMask targetMask;
    public float detectionRange = 80f;
    public float viewAngle = 45f;

    [Header("Weapon")]
    public Transform firePoint;
    public float fireRate = 1.2f;
    public int bodyDamage = 50;
    public int headDamage = 100;

    [Header("Aim")]
    public float aimSpeed = 4f;
    public float aimTolerance = 2f;

    [Header("Prediction")]
    public float predictionStrength = 0.3f;

    [Header("AI Behavior")]
    public float reactionTime = 0.4f;
    public float loseTargetTime = 2f;

    private Transform head;
    private float nextFire;
    private float seenTimer;
    private float reactionTimer;

    void Update()
    {
        if (!target || !firePoint) return;

        if (!IsTargetValid())
        {
            seenTimer = 0f;
            return;
        }

        HandleReaction();

        if (reactionTimer > 0f)
        {
            reactionTimer -= Time.deltaTime;
            return;
        }

        head = GetHead(target);
        if (!head) return;

        AimAtTarget();

        TryShoot();
    }

    // -------------------------
    // DETECTION LOGIC
    // -------------------------
    bool IsTargetValid()
    {
        Vector3 dir = target.position - transform.position;
        float dist = dir.magnitude;

        if (dist > detectionRange) return false;

        float angle = Vector3.Angle(transform.forward, dir.normalized);
        if (angle > viewAngle) return false;

        if (!HasLineOfSight(dir.normalized)) return false;

        return true;
    }

    bool HasLineOfSight(Vector3 dir)
    {
        if (Physics.Raycast(transform.position, dir, out RaycastHit hit, detectionRange))
        {
            return hit.transform.IsChildOf(target);
        }
        return false;
    }

    // -------------------------
    // AIM
    // -------------------------
    void AimAtTarget()
    {
        Vector3 targetPoint = head.position;

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb)
        {
            targetPoint += rb.linearVelocity * predictionStrength;
        }

        Vector3 dir = (targetPoint - firePoint.position).normalized;

        Quaternion rot = Quaternion.LookRotation(dir);

        firePoint.rotation = Quaternion.Slerp(
            firePoint.rotation,
            rot,
            aimSpeed * Time.deltaTime
        );
    }

    // -------------------------
    // SHOOT
    // -------------------------
    void TryShoot()
    {
        Vector3 dir = firePoint.forward;

        float angle = Vector3.Angle(firePoint.forward, (head.position - firePoint.position));

        if (Time.time < nextFire) return;
        if (angle > aimTolerance) return;

        if (!HasLineOfSight(dir)) return;

        nextFire = Time.time + fireRate;

        Shoot(dir);
    }

    void Shoot(Vector3 dir)
    {
        if (Physics.Raycast(firePoint.position, dir, out RaycastHit hit, detectionRange))
        {
            Health health = hit.collider.GetComponentInParent<Health>();
            if (!health) return;

            bool isHeadshot =
                head && (hit.collider.transform == head || hit.collider.transform.IsChildOf(head));

            int dmg = isHeadshot ? headDamage : bodyDamage;

            Debug.Log(isHeadshot ? "HEADSHOT" : "HIT");

            health.TakeDamage(dmg);
        }
    }

    // -------------------------
    // HEAD CACHE
    // -------------------------
    Transform GetHead(Transform t)
    {
        Animator anim = t.GetComponent<Animator>();
        if (!anim) return null;

        return anim.GetBoneTransform(HumanBodyBones.Head);
    }

    // -------------------------
    // REACTION SYSTEM
    // -------------------------
    void HandleReaction()
    {
        if (seenTimer < reactionTime)
        {
            seenTimer += Time.deltaTime;
            reactionTimer = reactionTime;
        }
    }
}
