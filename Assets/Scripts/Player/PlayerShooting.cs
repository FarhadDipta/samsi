using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private BulletPool bulletPool;

    [Header("Weapon Stats")]
    [SerializeField] private int damage = 25;
    [SerializeField] private float fireRate = 6f;
    [SerializeField] private float bulletSpeed = 14f;

    private Camera mainCam;
    private Vector2 aimScreenPos;
    private bool hasLookInput;
    private bool isFiring;
    private float nextFireTime;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    // Dipanggil oleh Player Input -> Events -> Player -> Look
    public void OnLook(InputAction.CallbackContext context)
    {
        aimScreenPos = context.ReadValue<Vector2>();
        hasLookInput = true;
    }

    // Dipanggil oleh Player Input -> Events -> Player -> Fire
    public void OnFire(InputAction.CallbackContext context)
    {
        // Tetap diperbarui saat pause agar tembakan tidak nyangkut ketika melepas klik UI
        isFiring = context.ReadValueAsButton();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        AimAtCursor();

        if (isFiring && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + (1f / Mathf.Max(0.1f, fireRate));
        }
    }

    private void AimAtCursor()
    {
        if (!hasLookInput || mainCam == null) return;

        Vector3 worldPos = mainCam.ScreenToWorldPoint(
            new Vector3(aimScreenPos.x, aimScreenPos.y, -mainCam.transform.position.z));
        Vector2 dir = (Vector2)(worldPos - transform.position);

        if (dir.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void Shoot()
    {
        if (bulletPool == null || firePoint == null) return;

        Vector2 dir = firePoint.right;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Projectile bullet = bulletPool.GetBullet(firePoint.position, Quaternion.Euler(0f, 0f, angle));
        bullet.Init(dir, bulletSpeed, damage, "Enemy", bulletPool);

        AudioManager.Instance?.PlayShoot();
    }

    public void AddDamage(int amount)
    {
        damage += amount;
    }

    public void AddFireRate(float amount)
    {
        fireRate += amount;
    }
}