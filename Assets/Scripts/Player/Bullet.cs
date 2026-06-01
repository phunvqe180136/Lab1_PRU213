using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Bullet va cham: " + other.gameObject.name + " | Tag: " + other.tag);

        if (other.CompareTag("Asteroid"))
        {
            Debug.Log("Bullet trung Asteroid!");
            Asteroid asteroid = other.GetComponent<Asteroid>();
            if (asteroid != null)
            {
                asteroid.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
