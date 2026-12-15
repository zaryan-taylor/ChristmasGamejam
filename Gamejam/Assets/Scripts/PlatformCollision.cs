using UnityEngine;

public class PlatformCollision : MonoBehaviour
{
    private Collider2D platformCollider;

    void Start()
    {
        platformCollider = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            Physics2D.IgnoreCollision(
                collision.collider,
                platformCollider
            );
        }
    }
}