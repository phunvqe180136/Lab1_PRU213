using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 direction = Random.insideUnitCircle.normalized;
        rb.linearVelocity = direction * speed;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
