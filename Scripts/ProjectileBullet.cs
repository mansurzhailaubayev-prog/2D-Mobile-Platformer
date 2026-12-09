using System.Collections;
using UnityEngine;

public class ProjectileBullet : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D bulletCol;
    private int damageAmount = 1;
    private Coroutine lifeCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bulletCol = GetComponent<Collider2D>();
    }

    public void Setup(Vector2 direction, EnemyStats stats, Collider2D shooterCol = null)
    {
        damageAmount = stats.damage;

        if (bulletCol != null && shooterCol != null)
        {
            Physics2D.IgnoreCollision(bulletCol, shooterCol, true);
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * stats.bulletSpeed;
        }

        if (lifeCoroutine != null) StopCoroutine(lifeCoroutine);
        lifeCoroutine = StartCoroutine(LifeTimer(stats.bulletLifeTime));
    }

    private IEnumerator LifeTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        ReturnToPool();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<ShooterEnemy>() != null || other.GetComponent<Boss>() != null) return;

        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
            }
            ReturnToPool();
        }
        else if (other.CompareTag("Ground") || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (lifeCoroutine != null)
        {
            StopCoroutine(lifeCoroutine);
            lifeCoroutine = null;
        }

        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (ObjectPool.Instance != null)
            ObjectPool.Instance.ReturnBullet(gameObject);
        else
            Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (lifeCoroutine != null)
        {
            StopCoroutine(lifeCoroutine);
            lifeCoroutine = null;
        }
    }
}