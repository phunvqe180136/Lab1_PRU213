using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public enum SizeType { Large, Medium, Small }

    public SizeType sizeType = SizeType.Large;
    public int maxHP = 6;
    public int currentHP;

    public float speed = 0.0000035f;
    public float rotationSpeed = 0.5f;

    public GameObject smallAsteroidPrefab;
    public GameObject[] starPrefabs;
    public float starDropChance = 0.4f;

    public float enableDamageWhenBelowY = 6.5f;
    private bool canTakeDamage = false;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        switch (sizeType)
        {
            case SizeType.Large:
                maxHP = 6;
                speed = 0.0000105f; // x3 speed
                rotationSpeed = 0.5f;
                enableDamageWhenBelowY = 6.5f;
                MakeAsteroidSmaller(gameObject);
                break;
            case SizeType.Medium:
                maxHP = 3;
                speed = 0.000015f; // x3 speed
                rotationSpeed = 0.75f;
                enableDamageWhenBelowY = 6.5f;
                MakeAsteroidSmaller(gameObject);
                break;
            case SizeType.Small:
                maxHP = 1;
                speed = 0.0000195f; // x3 speed
                rotationSpeed = 1f;
                enableDamageWhenBelowY = 6.5f;
                break;
        }
        currentHP = maxHP;

        canTakeDamage = false;

        Vector2 direction = new Vector2(Random.Range(-0.05f, 0.05f), -1f).normalized;
        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (!canTakeDamage && transform.position.y <= enableDamageWhenBelowY)
        {
            canTakeDamage = true;
            Debug.Log(gameObject.name + " - Da vao man hinh, co the bi ban!");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Play player hit sound
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlayPlayerHitSound();
            }

            Explosion explosion = other.GetComponent<Explosion>();
            if (explosion != null)
            {
                if (explosion.IsInvincible())
                {
                    Debug.Log("Player dang invincible - KHONG bi va cham!");
                    return;
                }
                explosion.TriggerExplosion();
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (!canTakeDamage)
        {
            return;
        }

        currentHP -= damage;

        // Play hit sound
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayHitSound();
        }

        if (currentHP <= 0)
        {
            DestroyAsteroid();
        }
    }

    void DestroyAsteroid()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.AddScore(2);
        }

        TryDropStar();

        if (sizeType != SizeType.Small && smallAsteroidPrefab != null)
        {
            SpawnSmallAsteroidsRandom();
        }

        int scoreValue = 0;
        switch (sizeType)
        {
            case SizeType.Large:
                scoreValue = 30;
                break;
            case SizeType.Medium:
                scoreValue = 15;
                break;
            case SizeType.Small:
                scoreValue = 5;
                break;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.AddScore(scoreValue);
        }

        Destroy(gameObject);
    }

    void SpawnSmallAsteroidsRandom()
    {
        int piecesToSpawn = 10;

        for (int i = 0; i < piecesToSpawn; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(
                Random.Range(-0.5f, 0.5f),
                Random.Range(-0.5f, 0.5f),
                0f
            );

            GameObject smallAsteroid = Instantiate(smallAsteroidPrefab, spawnPos, Quaternion.identity);

            Asteroid asteroid = smallAsteroid.GetComponent<Asteroid>();
            if (asteroid != null)
            {
                asteroid.sizeType = SizeType.Small;
                asteroid.maxHP = 1;
                asteroid.currentHP = 1;

                // Small asteroids are 1/2 of original size (x2 smaller)
                smallAsteroid.transform.localScale = new Vector3(
                    smallAsteroid.transform.localScale.x / 2f,
                    smallAsteroid.transform.localScale.y / 2f,
                    smallAsteroid.transform.localScale.z / 2f
                );
            }

            Rigidbody2D rbSmall = smallAsteroid.GetComponent<Rigidbody2D>();
            if (rbSmall != null)
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                float randomSpeed = Random.Range(0.000001f, 0.000007f);
                rbSmall.linearVelocity = randomDir * randomSpeed;
            }
        }
    }

    void MakeAsteroidSmaller(GameObject asteroidObj)
    {
        // Make asteroid 2 times SMALLER (x2 smaller)
        asteroidObj.transform.localScale = new Vector3(
            asteroidObj.transform.localScale.x / 2f,
            asteroidObj.transform.localScale.y / 2f,
            asteroidObj.transform.localScale.z / 2f
        );
    }

    void TryDropStar()
    {
        if (starPrefabs == null || starPrefabs.Length == 0) return;

        if (Random.value <= starDropChance)
        {
            Vector2 dropPos = transform.position;
            GameObject star = Instantiate(starPrefabs[Random.Range(0, starPrefabs.Length)], dropPos, Quaternion.identity);

            Rigidbody2D starRb = star.GetComponent<Rigidbody2D>();
            if (starRb != null)
            {
                starRb.linearVelocity = Random.insideUnitCircle * 0.000001f;
            }
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
