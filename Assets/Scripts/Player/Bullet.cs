using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;

    void Start()
    {
        // Make bullet smaller x2
        transform.localScale = new Vector3(
            transform.localScale.x / 2f,
            transform.localScale.y / 2f,
            transform.localScale.z / 2f
        );
    }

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
