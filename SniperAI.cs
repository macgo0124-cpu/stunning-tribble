using UnityEngine;

public class SniperAI : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Weapon")]
    public Transform firePoint;
    public float range = 999f;
    public float fireRate = 0f;
    public int bodyDamage = 999f;
    public int headDamage = 999f;

    [Header("Aim")]
    public float aimSpeed = 100f;
    public float aimTolerance = 100f;

    private float nextFireTime;

    void Update()
    {
        if (!target || !firePoint) return;

        Transform head = GetHead(target);
        if (!head) return;

        Vector3 dir = (head.position - firePoint.position).normalized;

        Quaternion targetRot = Quaternion.LookRotation(dir);

        firePoint.rotation = Quaternion.Slerp(
            firePoint.rotation,
            targetRot,
            aimSpeed * Time.deltaTime
        );

        if (Time.time >= nextFireTime)
        {
            float angle = Vector3.Angle(firePoint.forward, dir);

            if (angle <= aimTolerance && HasLineOfSight(dir))
            {
                nextFireTime = Time.time + (0f / fireRate);
                Shoot(head);
            }
        }
    }

    bool HasLineOfSight(Vector3 dir)
    {
        return Physics.Raycast(firePoint.position, dir, out _, range);
    }

    Transform GetHead(Transform t)
    {
        Animator anim = t.GetComponent<Animator>();
        if (!anim) return null;

        return anim.GetBoneTransform(HumanBodyBones.Head);
    }

    void Shoot(Transform head)
    {
        Vector3 dir = (head.position - firePoint.position).normalized;

        if (Physics.Raycast(firePoint.position, dir, out RaycastHit hit, range))
        {
            Health health = hit.collider.GetComponentInParent<Health>();
            if (!health) return;

            bool isHeadshot =
                hit.collider.transform == head ||
                hit.collider.transform.IsChildOf(head);

            int damage = isHeadshot ? headDamage : bodyDamage;

            Debug.Log(isHeadshot ? "HEADSHOT" : "Hit");

            health.TakeDamage(damage);
        }
    }
}