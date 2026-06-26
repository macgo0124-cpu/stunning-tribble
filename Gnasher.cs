using System.Collections;
using UnityEngine;

public class Gnasher : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Camera playerCamera;

    [Header("Daño")]
    [SerializeField] private float pelletDamage = 8f;
    [SerializeField] private int pelletCount = 10;

    [Header("Rango")]
    [SerializeField] private float maxRange = 20f;

    [Header("Spread")]
    [SerializeField] private float hipSpread = 0.10f;
    [SerializeField] private float adsSpread = 0.04f;
    [SerializeField] private float adsBlend; // opcional externo

    [Header("Munición")]
    [SerializeField] private int magazineSize = 8;
    [SerializeField] private float reloadTime = 2f;

    [Header("Cadencia")]
    [SerializeField] private float fireRate = 1.1f;

    [Header("Daño por distancia")]
    [SerializeField] private AnimationCurve damageFalloff =
        AnimationCurve.EaseInOut(0, 1, 1, 0.4f);

    private int currentAmmo;
    private bool isReloading;
    private float nextFireTime;

    void Start()
    {
        currentAmmo = magazineSize;
    }

    void Update()
    {
        if (isReloading) return;

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    // -------------------------
    // SHOOT CORE
    // -------------------------
    void Shoot()
    {
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        currentAmmo--;
        nextFireTime = Time.time + fireRate;

        Vector3 origin = playerCamera.transform.position;
        Vector3 forward = playerCamera.transform.forward;

        float spread = Mathf.Lerp(hipSpread, adsSpread, adsBlend);

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 dir = ApplySpread(forward, spread);

            if (Physics.Raycast(origin, dir, out RaycastHit hit, maxRange))
            {
                Health health = hit.collider.GetComponentInParent<Health>();
                if (health == null) continue;

                float distance01 = hit.distance / maxRange;
                float falloff = damageFalloff.Evaluate(distance01);

                float finalDamage = pelletDamage * falloff;

                bool isHeadshot = hit.collider.CompareTag("Head");

                if (isHeadshot)
                    finalDamage *= 1.8f;

                health.TakeDamage(finalDamage);
            }
        }
    }

    // -------------------------
    // SPREAD SYSTEM (CONE)
    // -------------------------
    Vector3 ApplySpread(Vector3 forward, float spread)
    {
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 up = Vector3.Cross(forward, right);

        float x = Random.Range(-1f, 1f) * spread;
        float y = Random.Range(-1f, 1f) * spread;

        return (forward + right * x + up * y).normalized;
    }

    // -------------------------
    // RELOAD
    // -------------------------
    IEnumerator Reload()
    {
        isReloading = true;

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magazineSize;
        isReloading = false;
    }
}
