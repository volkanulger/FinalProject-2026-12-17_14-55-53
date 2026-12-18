using UnityEngine;

// Projectile
public class Projectile : MonoBehaviour
{
    public int damage = 10;
    public GameObject explodeEffect;

    // Start
    void Start()
    {
        // Lifetime
        Destroy(gameObject, 5f);
    }

    // Collision
    void OnTriggerEnter2D(Collider2D other)
    {
        // Player
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.GetHurt(damage);
            Explode();
        }
        // Ground
        else if (other.CompareTag("Ground"))
        {
            Explode();
        }
    }

    // Explode
    void Explode()
    {
        Instantiate(explodeEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
