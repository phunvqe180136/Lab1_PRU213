using UnityEngine;

public class Shooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 400000f; // Tang x200
    public float fireRate = 0.1f;
    public float bulletSpreadX = 0.4f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Debug.Log("=== SHOOTING ===");

        // Play shoot sound
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayShootSound();
        }

        int gunLevel = 1;
        if (GameManager.instance != null)
        {
            gunLevel = GameManager.instance.gunLevel;
        }

        Vector3 basePos = transform.position;

        switch (gunLevel)
        {
            case 1:
                CreateBullet(basePos);
                break;

            case 2:
                CreateBullet(basePos + Vector3.left * bulletSpreadX);
                CreateBullet(basePos + Vector3.right * bulletSpreadX);
                break;

            case 3:
                CreateBullet(basePos);
                CreateBullet(basePos + Vector3.left * bulletSpreadX);
                CreateBullet(basePos + Vector3.right * bulletSpreadX);
                break;

            case 4:
                CreateBullet(basePos + Vector3.left * bulletSpreadX * 1.5f);
                CreateBullet(basePos + Vector3.right * bulletSpreadX * 1.5f);
                CreateBullet(basePos + Vector3.left * bulletSpreadX * 0.5f);
                CreateBullet(basePos + Vector3.right * bulletSpreadX * 0.5f);
                break;

            case 5:
            default:
                CreateBullet(basePos);
                CreateBullet(basePos + Vector3.left * bulletSpreadX);
                CreateBullet(basePos + Vector3.right * bulletSpreadX);
                CreateBullet(basePos + Vector3.left * bulletSpreadX * 2f);
                CreateBullet(basePos + Vector3.right * bulletSpreadX * 2f);
                break;
        }
    }

    void CreateBullet(Vector3 position)
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("Bullet Prefab is NULL!");
            return;
        }

        GameObject bullet = Instantiate(bulletPrefab, position, Quaternion.Euler(0, 0, -90f));

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.up * bulletSpeed;
            rb.gravityScale = 0;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        Debug.Log("Bullet created - Speed: " + bulletSpeed);
    }
}
