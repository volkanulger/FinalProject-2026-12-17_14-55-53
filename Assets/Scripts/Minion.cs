using UnityEngine;

// Minion
public class Minion : MonoBehaviour
{
    // References
    public Animator animController;
    public SpriteRenderer minionSprite;
    public PlayerController player;

    // Stats
    public int health = 20;
    public float moveSpeed = 2.5f;
    public int damage = 5;
    public float attackRange = 1.3f;
    public float attackDelay = 1.5f;
    float nextAttackTime = 0f;

    // Effects
    public GameObject biteEffect;
    public GameObject deathEffect;

    // Update
    void Update()
    {
        // Stop
        if (health <= 0 || player == null || player.health <= 0)
        {
            return;
        }

        // Target
        Vector3 target = player.transform.position + Vector3.up * 1.2f;
        float distance = Vector2.Distance(transform.position, target);

        // Flip
        minionSprite.flipX = target.x < transform.position.x;

        // Chase
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        }
        // Attack
        else if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackDelay;
            animController.SetTrigger("Attack");
            Invoke("Bite", 0.4f);
        }
    }

    // Bite
    public void Bite()
    {
        if (health <= 0)
        {
            return;
        }
        Vector3 target = player.transform.position + Vector3.up * 1.2f;
        if (Vector2.Distance(transform.position, target) <= attackRange + 0.5f)
        {
            Instantiate(biteEffect, target, Quaternion.identity);
            player.GetHurt(damage);
        }
    }

    // Hurt
    public void GetHurt(int amount)
    {
        if (health <= 0)
        {
            return;
        }
        health = health - amount;
        if (health <= 0)
        {
            Die();
        }
        else
        {
            animController.SetTrigger("Hurt");
            // Knockback
            float push = minionSprite.flipX ? 0.8f : -0.8f;
            transform.position = transform.position + new Vector3(push, 0, 0);
        }
    }

    // Die
    public void Die()
    {
        health = 0;
        CancelInvoke();
        animController.SetBool("Death", true);
        GetComponent<Collider2D>().enabled = false;
        Instantiate(deathEffect, transform.position, Quaternion.identity);
        Destroy(gameObject, 1f);
    }
}
