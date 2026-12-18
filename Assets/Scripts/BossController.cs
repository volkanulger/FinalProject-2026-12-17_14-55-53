using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    // References
    public Animator animController;
    public SpriteRenderer bossSprite;
    public PlayerController player;
    public GameUI gameUI;

    // Health
    public int maxHealth = 150;
    public int health = 150;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    // Attack
    public float attackDelay = 2.5f;     // Cooldown
    public float meleeRange = 3.5f;      // Range
    public int meleeDamage = 15;
    public Transform throwPoint;
    public GameObject projectilePrefab;
    public float projectileSpeed = 7f;
    public int projectileDamage = 10;

    // Phase2
    public bool isPhase2 = false;
    public bool isTransforming = false;
    public float moveSpeed = 1.5f;
    public GameObject angryAura;         // Aura
    public GameObject minionPrefab;
    public Transform[] minionSpawnPoints;
    public float minionSpawnDelay = 7f;

    // Effects
    public GameObject throwEffect;       // Throw
    public GameObject meleeEffect;       // Punch
    public GameObject phase2Effect;      // Rage
    public GameObject deathEffect;       // Death

    // State
    bool isDead = false;

    // Start
    void Start()
    {
        health = maxHealth;
        UpdateHealthUI();
        Invoke("Attack", attackDelay);
    }

    // Update
    void Update()
    {
        // Stop
        if (isDead || isTransforming || player.health <= 0)
        {
            animController.SetBool("IsMoving", false);
            return;
        }

        // Face
        FacePlayer();

        // Chase
        bool moving = false;
        float distance = Mathf.Abs(player.transform.position.x - transform.position.x);
        bool canMove = animController.GetCurrentAnimatorStateInfo(0).IsName("Idle") || animController.GetCurrentAnimatorStateInfo(0).IsName("Run");
        if (isPhase2 && distance > meleeRange - 0.5f && canMove)
        {
            Vector3 target = new Vector3(player.transform.position.x, transform.position.y, 0);
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            moving = true;
        }
        animController.SetBool("IsMoving", moving);
    }

    // Flip
    void FacePlayer()
    {
        float size = Mathf.Abs(transform.localScale.x);
        if (player.transform.position.x < transform.position.x)
        {
            transform.localScale = new Vector3(-size, transform.localScale.y, 1);
        }
        else
        {
            transform.localScale = new Vector3(size, transform.localScale.y, 1);
        }
    }

    // Loop
    public void Attack()
    {
        if (isDead || player.health <= 0)
        {
            return;
        }

        // Melee
        float distance = Mathf.Abs(player.transform.position.x - transform.position.x);
        if (distance < meleeRange)
        {
            animController.SetTrigger("Attack");
            Invoke("MeleeHit", 0.6f);
        }
        // Ranged
        else
        {
            animController.SetTrigger("Throw");
            Invoke("ThrowProjectile", 0.6f);
        }

        // Repeat
        Invoke("Attack", attackDelay);
    }

    // Punch
    public void MeleeHit()
    {
        if (isDead)
        {
            return;
        }
        Instantiate(meleeEffect, throwPoint.position, Quaternion.identity);
        float distance = Mathf.Abs(player.transform.position.x - transform.position.x);
        if (distance < meleeRange)
        {
            player.GetHurt(meleeDamage);
        }
    }

    // Throw
    public void ThrowProjectile()
    {
        if (isDead)
        {
            return;
        }
        Instantiate(throwEffect, throwPoint.position, Quaternion.identity);

        // Aim
        Vector2 direction = (player.transform.position + Vector3.up * 0.8f - throwPoint.position).normalized;
        if (isPhase2)
        {
            // Triple
            SpawnProjectile(Quaternion.Euler(0, 0, 15) * direction);
            SpawnProjectile(direction);
            SpawnProjectile(Quaternion.Euler(0, 0, -15) * direction);
        }
        // Single
        else
        {
            SpawnProjectile(direction);
        }
    }

    // Spawn
    void SpawnProjectile(Vector2 direction)
    {
        GameObject p = Instantiate(projectilePrefab, throwPoint.position, Quaternion.identity);
        p.GetComponent<Projectile>().damage = projectileDamage;
        p.GetComponent<Rigidbody2D>().linearVelocity = direction * projectileSpeed;
    }

    // Hurt
    public void GetHurt(int damage)
    {
        if (isDead || isTransforming)
        {
            return;
        }
        health = health - damage;
        if (health < 0)
        {
            health = 0;
        }
        UpdateHealthUI();
        // Flash
        bossSprite.color = Color.red;
        Invoke("ResetColor", 0.15f);

        // Phase
        if (health <= 0)
        {
            if (isPhase2 == false)
            {
                StartPhase2();
            }
            else
            {
                Die();
            }
        }
        else if (animController.GetCurrentAnimatorStateInfo(0).IsName("Idle") || animController.GetCurrentAnimatorStateInfo(0).IsName("Run"))
        {
            // Armor
            animController.SetTrigger("Hurt");
        }
    }

    // Enrage
    public void StartPhase2()
    {
        isTransforming = true;
        CancelInvoke();
        animController.SetTrigger("Hurt");
        Instantiate(phase2Effect, transform.position + Vector3.up, Quaternion.identity);
        angryAura.SetActive(true);

        // Buff
        isPhase2 = true;
        health = maxHealth;
        attackDelay = 1.6f;
        projectileSpeed = 9f;
        meleeDamage = 20;
        healthBar.color = new Color(0.6f, 0f, 0.8f);
        UpdateHealthUI();

        Invoke("EndTransform", 1.5f);
    }

    // Resume
    public void EndTransform()
    {
        isTransforming = false;
        ResetColor();
        Invoke("Attack", 0.5f);
        InvokeRepeating("SpawnMinion", 1f, minionSpawnDelay);
    }

    // Summon
    public void SpawnMinion()
    {
        if (isDead || player.health <= 0)
        {
            return;
        }
        // Random
        Transform point = minionSpawnPoints[Random.Range(0, minionSpawnPoints.Length)];
        GameObject m = Instantiate(minionPrefab, point.position, Quaternion.identity);
        m.GetComponent<Minion>().player = player;
    }

    // Die
    public void Die()
    {
        isDead = true;
        CancelInvoke();
        animController.SetBool("Death", true);
        angryAura.SetActive(false);
        GetComponent<Collider2D>().enabled = false;
        Instantiate(deathEffect, transform.position + Vector3.up, Quaternion.identity);

        // Cleanup
        Minion[] minions = FindObjectsByType<Minion>();
        foreach (Minion m in minions)
        {
            m.Die();
        }
        // Win
        gameUI.ShowGameOver("YOU WIN!", new Color(1f, 0.85f, 0.2f));
    }

    // Color
    public void ResetColor()
    {
        if (isPhase2)
        {
            bossSprite.color = new Color(1f, 0.55f, 0.55f);   // Angry
        }
        else
        {
            bossSprite.color = Color.white;
        }
    }

    // UI
    void UpdateHealthUI()
    {
        if (isPhase2)
        {
            healthText.text = "MUSHROOM KING (ENRAGED): " + health.ToString();
        }
        else
        {
            healthText.text = "MUSHROOM KING: " + health.ToString();
        }
        healthBar.fillAmount = (float)health / maxHealth;
    }
}
