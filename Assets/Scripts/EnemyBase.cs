using UnityEngine;

/// <summary>
/// 모든 적의 부모 클래스. 체력, 피격, 넉백, 사망을 공통 처리.
/// </summary>
public abstract class EnemyBase : MonoBehaviour
{
    [Header("기본 스탯")]
    public int maxHealth = 3;
    public int contactDamage = 1;
    public float knockbackForce = 6f;
    public float knockbackDuration = 0.15f;

    protected int currentHealth;
    protected Rigidbody2D rb;
    protected bool isKnockback;
    protected float knockbackTimer;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    protected virtual void FixedUpdate()
    {
        if (isKnockback)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            if (knockbackTimer <= 0f)
            {
                isKnockback = false;
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        EnemyBehavior();
    }

    /// <summary>
    /// 각 적 고유의 행동 패턴. 자식 클래스에서 구현.
    /// </summary>
    protected abstract void EnemyBehavior();

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // 플레이어 반대 방향으로 넉백
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector2 knockDir = ((Vector2)transform.position
                - (Vector2)player.transform.position).normalized;
            rb.linearVelocity = knockDir * knockbackForce;
            isKnockback = true;
            knockbackTimer = knockbackDuration;
        }

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        // 추후 드롭 아이템 스폰 로직 추가 가능
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 추후 PlayerHealth.TakeDamage(contactDamage) 호출
            Debug.Log($"[{gameObject.name}] Player에게 {contactDamage} 데미지!");
        }
    }
}
