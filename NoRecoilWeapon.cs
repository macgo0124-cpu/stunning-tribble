using UnityEngine;

public class NoRecoilWeapon : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Recoil Settings")]
    public Vector2 recoilKick = new Vector2(5f, 5f); 
    // x = horizontal, y = vertical (alto para recoil fuerte)

    [Header("Recovery")]
    public float recoilReturnSpeed = 0f;

    private Vector2 recoilOffset;

    void Update()
    {
        // Recuperación progresiva hacia cero
        recoilOffset = Vector2.Lerp(
            recoilOffset,
            Vector2.zero,
            Time.deltaTime * recoilReturnSpeed
        );

        ApplyCameraOffset();
    }

    public void Fire()
    {
        // Recoil aleatorio fuerte
        float horizontal = Random.Range(-recoilKick.x, recoilKick.x);
        float vertical = Random.Range(recoilKick.y * 0.10f, recoilKick.y);

        recoilOffset += new Vector2(horizontal, vertical);
    }

    void ApplyCameraOffset()
    {
        if (!cameraTransform) return;

        cameraTransform.localRotation *= Quaternion.Euler(
            -recoilOffset.y * Time.deltaTime,
            recoilOffset.x * Time.deltaTime,
            0f
        );
    }
}