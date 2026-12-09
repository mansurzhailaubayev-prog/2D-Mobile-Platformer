using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    [Header("Data & References")]
    [SerializeField] private EnemyStats stats;
    public Image hpBar;
    public GameObject bossBulletPrefab;
    public Transform firePoint;

    private int currentHealth;
    private float attackTimer = 0f;
    private Transform player;
    private Collider2D bossCol;

    void Start()
    {
        bossCol = GetComponent<Collider2D>();
        currentHealth = stats != null ? stats.maxHealth : 10;

        if (hpBar == null)
        {
            GameObject barObj = GameObject.Find("BossHPBar");
            if (barObj != null)
            {
                hpBar = barObj.GetComponent<Image>();
            }
        }

        UpdateHPBar();

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (stats == null) return;

        attackTimer += Time.deltaTime;
        if (attackTimer >= stats.cooldownTime)
        {
            Attack();
            attackTimer = 0f;
        }
    }

    void Attack()
    {
        if (firePoint != null)
        {
            Vector2 shootDirection = Vector2.left;
            if (player != null)
            {
                shootDirection = (player.position - firePoint.position).normalized;
            }

            GameObject bullet = ObjectPool.Instance != null
                ? ObjectPool.Instance.GetBullet(firePoint.position, Quaternion.identity)
                : (bossBulletPrefab != null ? Instantiate(bossBulletPrefab, firePoint.position, Quaternion.identity) : null);

            if (bullet != null)
            {
                ProjectileBullet bulletScript = bullet.GetComponent<ProjectileBullet>();
                if (bulletScript != null)
                {
                    bulletScript.Setup(shootDirection, stats, bossCol);
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHPBar();

        JuiceManager.Instance?.PlayHitFX(transform.position);
        GetComponent<HitFlashEffect>()?.Flash();

        if (currentHealth <= 0)
        {
            AudioManager.Instance?.PlayWin();
            JuiceManager.Instance?.PlayDeathFX(transform.position);
            JuiceManager.Instance?.PlayWinFX(transform.position);

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.UnlockLevel(4);
            }
            SceneController.instance?.LoadNextLevel();
            Destroy(gameObject);
        }
        else
        {
            AudioManager.Instance?.PlayHit();
        }
    }

    void UpdateHPBar()
    {
        if (hpBar != null && stats != null)
            hpBar.fillAmount = (float)currentHealth / stats.maxHealth;
    }
}