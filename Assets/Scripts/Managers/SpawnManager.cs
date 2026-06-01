using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] largeAsteroidPrefabs;
    public GameObject[] mediumAsteroidPrefabs;

    public float baseAsteroidSpawnRate = 4f;
    public float minSpawnRate = 1f;

    private float nextLargeSpawn = 0f;
    private float nextMediumSpawn = 0f;
    private float gameStartTime;

    void Start()
    {
        gameStartTime = Time.time;
    }

    void Update()
    {
        // Spawn Large asteroid
        if (Time.time >= nextLargeSpawn)
        {
            SpawnAsteroid("Large");
            nextLargeSpawn = Time.time + GetCurrentSpawnRate();
        }

        // Spawn Medium asteroid (nhanh hon)
        if (Time.time >= nextMediumSpawn)
        {
            SpawnAsteroid("Medium");
            nextMediumSpawn = Time.time + GetCurrentSpawnRate() * 0.5f;
        }
    }

    float GetCurrentSpawnRate()
    {
        float elapsed = Time.time - gameStartTime;
        // Tang toc do spawn theo thoi gian (cham hon)
        float rate = baseAsteroidSpawnRate - (elapsed / 60f) * 0.5f;
        return Mathf.Clamp(rate, minSpawnRate, baseAsteroidSpawnRate);
    }

    void SpawnAsteroid(string size)
    {
        Vector2 spawnPos = GetRandomSpawnPosition();
        GameObject prefabToSpawn = null;

        if (size == "Large" && largeAsteroidPrefabs != null && largeAsteroidPrefabs.Length > 0)
        {
            prefabToSpawn = largeAsteroidPrefabs[Random.Range(0, largeAsteroidPrefabs.Length)];
        }
        else if (size == "Medium" && mediumAsteroidPrefabs != null && mediumAsteroidPrefabs.Length > 0)
        {
            prefabToSpawn = mediumAsteroidPrefabs[Random.Range(0, mediumAsteroidPrefabs.Length)];
        }

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }
    }

    Vector2 GetRandomSpawnPosition()
    {
        return new Vector2(Random.Range(-8f, 8f), 6f);
    }
}
