using System.Collections;
using UnityEngine;

public class Gnasher : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Camera playerCamera;

    [Header("Daño")]
    [SerializeField] private float damagePerPellet = 100f;
    [SerializeField] private int pelletCount = 50;
    [SerializeField] private float range = 50f;
    [SerializeField] private float spread = 0.00f;

    [Header("Munición")]
    [SerializeField] private int magazineSize = 8;
    [SerializeField] private float reloadTime = 2.0f;

    [Header("Cadencia")]
    [SerializeField] private float fireRate = 1.0f;

    private int currentAmmo;
    private bool isReloading;
    private float nextFireTime;

    private void Start()
    {
        currentAmmo = magazineSize;
    }

    private void Update()
    {
        if (isReloading)
            return;

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButtonDown("B") && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        currentAmmo--;
        nextFireTime = Time.time + (1f / fireRate);

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 direction = playerCamera.transform.forward;

            direction += new Vector3(
                Random.Range(-spread, spread),
                Random.Range(-spread, spread),
                Random.Range(-spread, spread)
            );

            if (Physics.Raycast(
                playerCamera.transform.position,
                direction.normalized,
                out RaycastHit hit,
                range))
            {
                Health target = hit.collider.GetComponent<Health>();

                if (target != null)
                {
                    target.TakeDamage(damagePerPellet);
                }
            }
        }

        Debug.Log($"Disparo. Munición restante: {currentAmmo}");
    }

    private IEnumerator Reload()
    {
        isReloading = true;

        Debug.Log("Recargando...");
        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magazineSize;
        isReloading = false;

        Debug.Log("Recarga completada.");
    }
}