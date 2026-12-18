using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    // References
    public Animator animController;
    public Rigidbody2D rb;
    public SpriteRenderer playerSprite;
    public GameUI gameUI;

    // Health
    public int maxHealth = 100;
    public int health = 100;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    // Movement
    public float moveSpeed = 6f;
    public float jumpForce = 14f;
    public bool isGrounded = false;

    // Sword
    public Transform attackPoint;
    public float attackRange = 1.4f;
    public int attackDamage = 10;
    public float attackCooldown = 0.45f;
    float nextAttackTime = 0f;

    // Block
    public bool isBlocking = false;

    // Effects
    public GameObject slashEffect;      // Slash
    public GameObject swordHitEffect;   // Hit
    public GameObject hurtEffect;       // Hurt
    public GameObject blockEffect;      // Shield
    public GameObject blockHitEffect;   // Blocked

    // Start
    void Start()
    {
        health = maxHealth;
        UpdateHealthUI();
    }

    // Update
    void Update()
    {
        // Dead
        if (health <= 0)
        {
            return;
        }

        // Movement
        float move = 0;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1;
        }

        // Block
        isBlocking = Keyboard.current.kKey.isPressed || Mouse.current.rightButton.isPressed;
        if (isBlocking && isGrounded)
        {
            move = 0;
        }
        else
        {
            isBlocking = false;
        }
        animController.SetBool("Block", isBlocking);
        blockEffect.SetActive(isBlocking);

        // Velocity
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        // Flip
        if (move > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        }
        if (move < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        }

        // Jump
        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        // Attack
        if ((Keyboard.current.jKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame) && !isBlocking && Time.time >= nextAttackTime)
        {
            Attack();
        }

        // Animation
        animController.SetFloat("Speed", Mathf.Abs(move));
        animController.SetBool("IsGrounded", isGrounded);
    }

    // Attack
    public void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;
        animController.SetTrigger("Attack");
        slashEffect.SetActive(false);
        slashEffect.SetActive(true);
        // Delay
        Invoke("DealDamage", 0.2f);
    }

    // Damage
    public void DealDamage()
    {
        if (health <= 0)
        {
            return;
        }
        // Overlap
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);
        foreach (Collider2D hit in hits)
        {
            // Boss
            BossController boss = hit.GetComponent<BossController>();
            if (boss != null && boss.health > 0)
            {
                boss.GetHurt(attackDamage);
                Instantiate(swordHitEffect, hit.bounds.center, Quaternion.identity);
            }
            // Minion
            Minion minion = hit.GetComponent<Minion>();
            if (minion != null && minion.health > 0)
            {
                minion.GetHurt(attackDamage);
                Instantiate(swordHitEffect, hit.bounds.center, Quaternion.identity);
            }
        }
    }

    // Hurt
    public void GetHurt(int damage)
    {
        if (health <= 0)
        {
            return;
        }
        // Blocked
        if (isBlocking)
        {
            Instantiate(blockHitEffect, transform.position + Vector3.up, Quaternion.identity);
            return;
        }

        // Health
        health = health - damage;
        if (health < 0)
        {
            health = 0;
        }
        UpdateHealthUI();
        // Effect
        Instantiate(hurtEffect, transform.position + Vector3.up, Quaternion.identity);
        playerSprite.color = Color.red;
        Invoke("ResetColor", 0.2f);

        // Death
        if (health <= 0)
        {
            Die();
        }
        else
        {
            animController.SetTrigger("Hurt");
        }
    }

    // Die
    public void Die()
    {
        animController.SetBool("Death", true);
        rb.linearVelocity = Vector2.zero;
        blockEffect.SetActive(false);
        gameUI.ShowGameOver("YOU LOSE", Color.red);
    }

    // Color
    public void ResetColor()
    {
        playerSprite.color = Color.white;
    }

    // UI
    void UpdateHealthUI()
    {
        healthText.text = "Player: " + health.ToString();
        healthBar.fillAmount = (float)health / maxHealth;
    }

    // Grounded
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    // Airborne
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // Gizmo
    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}
