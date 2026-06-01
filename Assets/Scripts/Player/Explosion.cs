using UnityEngine;
using System.Collections;

public class Explosion : MonoBehaviour
{
    public GameObject explosionEffectPrefab;
    public float explosionDuration = 0.5f;
    public Vector3 respawnPosition = new Vector3(0f, -3f, 0f);

    private bool isExploding = false;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D collider2D;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        collider2D = GetComponent<Collider2D>();
    }

    public void TriggerExplosion()
    {
        if (isExploding) return;
        StartCoroutine(ExplosionSequence());
    }

    public bool IsInvincible()
    {
        return isInvincible;
    }

    IEnumerator ExplosionSequence()
    {
        isExploding = true;
        isInvincible = true;
        Debug.Log("Explosion triggered!");

        // Hien hieu ung no
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, explosionDuration);
        }

        // Tat sprite va collider
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (collider2D != null) collider2D.enabled = false;
        Debug.Log("Player hidden");

        yield return new WaitForSeconds(1f);

        // Di chuyen ve vi tri ban dau
        transform.position = respawnPosition;
        Debug.Log("Player respawned at " + respawnPosition);

        // Bat lai sprite
        if (spriteRenderer != null) spriteRenderer.enabled = true;

        // Nhap nhay 10 lan (2 giay) - COLLIDER VAN TAT
        for (int i = 0; i < 10; i++)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.2f);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        // Cho them 0.5 giay nua truoc khi bat collider
        yield return new WaitForSeconds(0.5f);

        // Chi bat collider SAU KHI NHAP NHAY XONG
        if (collider2D != null) collider2D.enabled = true;

        Debug.Log("Invincibility ended");
        isInvincible = false;
        isExploding = false;
    }
}
