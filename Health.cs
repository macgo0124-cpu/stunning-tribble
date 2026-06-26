using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        Debug.Log($"{name} recibió {damage} de daño. Vida restante: {currentHealth}");

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        Debug.Log($"{name} murió");
        Destroy(gameObject);
    }public static class DamageLogic
{
    public static float CalculateHeadshotDamage(float baseDamage, float headshotMultiplier)
    {
        return baseDamage * headshotMultiplier;
    }using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera cam;

    [Header("Weapon Stats")]
    [SerializeField] private float damage = 30f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float headshotMultiplier = 2f;

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Health health = hit.collider.GetComponentInParent<Health>();

            if (health == null)
                return;

            // 🔥 LÓGICA: TODO ES HEADSHOT
            float finalDamage = DamageLogic.CalculateHeadshotDamage(
                damage,
                headshotMultiplier
            );

            health.TakeDamage(finalDamage);

            Debug.Log($"HEADSHOT forzado | Daño: {finalDamage}");
        }
    }
}

