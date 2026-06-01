using UnityEngine;

public class StarCollect : MonoBehaviour
{
    public int starValue = 10;
    public float speed = 3f;

    private Vector2 velocity;
    private Vector2 screenBounds = new Vector2(8f, 5f);

    void Start()
    {
        if (gameObject.name.ToLower().Contains("large"))
        {
            starValue = 20;
        }

        // Random direction
        float angle = Random.Range(0f, 360f);
        velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
    }

    void Update()
    {
        // Di chuyen
        Vector3 pos = transform.position;
        pos.x += velocity.x * Time.deltaTime;
        pos.y += velocity.y * Time.deltaTime;

        // Kiem tra mep
        if (pos.y < -screenBounds.y)
        {
            pos.y = -screenBounds.y;
            velocity.y = Mathf.Abs(velocity.y);
        }
        else if (pos.y > screenBounds.y)
        {
            pos.y = screenBounds.y;
            velocity.y = -Mathf.Abs(velocity.y);
        }

        if (pos.x < -screenBounds.x)
        {
            pos.x = -screenBounds.x;
            velocity.x = Mathf.Abs(velocity.x);
        }
        else if (pos.x > screenBounds.x)
        {
            pos.x = screenBounds.x;
            velocity.x = -Mathf.Abs(velocity.x);
        }

        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Star va cham voi: " + other.gameObject.name);

        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore(starValue);
            }
            Debug.Log("Collected star! +" + starValue + " points");
            Destroy(gameObject);
        }
    }
}
