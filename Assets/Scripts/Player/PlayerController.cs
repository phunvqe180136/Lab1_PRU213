using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    private float minX = -8f;
    private float maxX = 8f;
    private float minY = -5f;
    private float maxY = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveX, moveY);
        rb.linearVelocity = movement * speed;

        Vector2 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            Debug.Log("Player va cham Asteroid!");
            Explosion explosion = GetComponent<Explosion>();
            if (explosion != null)
            {
                explosion.TriggerExplosion();
            }

            if (GameManager.instance != null)
            {
                GameManager.instance.TakeDamage();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {
            Debug.Log("Player va cham Asteroid (Trigger)!");
            Explosion explosion = GetComponent<Explosion>();
            if (explosion != null)
            {
                explosion.TriggerExplosion();
            }

            if (GameManager.instance != null)
            {
                GameManager.instance.TakeDamage();
            }
        }
    }
}
