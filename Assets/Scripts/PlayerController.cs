using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("이동")]
    public float moveSpeed = 5f;

    [Header("공격")]
    public float attackDuration = 0.3f;
    public float attackCooldown = 0.5f;
    public float swordLength = 0.8f;
    public float swordWidth = 0.4f;
    public int attackDamage = 1;
    public LayerMask enemyLayer;

    // 상태
    private Rigidbody2D rb;
    private Vector2 facingDirection = Vector2.down;
    private bool isAttacking;
    private bool inputLocked;
    private float attackTimer;
    private float cooldownTimer;

    // 검 히트박스 (자식 오브젝트로 시각화 가능)
    private bool hasHitThisSwing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 쿨다운 감소
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        // 룸 전환 중 모든 입력 차단
        if (inputLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 공격 중이면 이동 불가, 공격 판정만 처리
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;

            // 공격 판정 (1회만)
            if (!hasHitThisSwing)
            {
                SwordHitDetection();
                hasHitThisSwing = true;
            }

            if (attackTimer <= 0f)
                isAttacking = false;

            return; // 공격 중 이동 입력 무시
        }

        HandleMovement();
        HandleAttack();
    }

    void FixedUpdate()
    {
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // ── 4방향 이동 (대각선 없음, 젤다 1 스타일) ──
    void HandleMovement()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        Vector2 input = Vector2.zero;

        // 마지막에 누른 축만 적용 (4방향 강제)
        bool up = kb.upArrowKey.isPressed;
        bool down = kb.downArrowKey.isPressed;
        bool left = kb.leftArrowKey.isPressed;
        bool right = kb.rightArrowKey.isPressed;

        // 수직 입력 우선 (원작 느낌), 동시 입력 시 마지막 방향 유지
        if (up && !down) input.y = 1f;
        else if (down && !up) input.y = -1f;

        if (left && !right) input.x = -1f;
        else if (right && !left) input.x = 1f;

        // 대각선 방지: 한 축만 허용
        if (input.x != 0f && input.y != 0f)
        {
            // 수평 입력 우선 (원작 동작)
            input.y = 0f;
        }

        if (input != Vector2.zero)
            facingDirection = input;

        rb.linearVelocity = input * moveSpeed;
    }

    // ── Z키 검 찌르기 (원작 고증: thrust, not swing) ──
    void HandleAttack()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.zKey.wasPressedThisFrame && cooldownTimer <= 0f)
        {
            isAttacking = true;
            attackTimer = attackDuration;
            cooldownTimer = attackCooldown;
            hasHitThisSwing = false;
            rb.linearVelocity = Vector2.zero;
        }
    }

    // ── 검 히트박스: 직사각형 판정 (찌르기) ──
    void SwordHitDetection()
    {
        // 검 판정 위치 = 플레이어 앞쪽
        Vector2 swordCenter = (Vector2)transform.position
            + facingDirection * (swordLength * 0.5f + 0.1f);

        // 방향에 따라 가로/세로 크기 결정
        Vector2 boxSize;
        if (facingDirection.x != 0f)
            boxSize = new Vector2(swordLength, swordWidth); // 좌우: 가로로 긴 박스
        else
            boxSize = new Vector2(swordWidth, swordLength); // 상하: 세로로 긴 박스

        Collider2D[] hits = Physics2D.OverlapBoxAll(swordCenter, boxSize, 0f, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            // IDamageable 인터페이스 대신 직접 호출 (프로토타입)
            EnemyBase enemy = hit.GetComponent<EnemyBase>();
            if (enemy != null)
                enemy.TakeDamage(attackDamage);
        }
    }

    // ── 외부 접근용 ──
    public Vector2 GetFacingDirection() => facingDirection;
    public bool IsAttacking() => isAttacking;

    /// <summary>
    /// 룸 전환 시 입력 잠금/해제 (RoomCamera에서 호출)
    /// </summary>
    public void SetInputLock(bool locked) => inputLocked = locked;

    // ── Scene 뷰에서 검 범위 시각화 ──
    void OnDrawGizmosSelected()
    {
        Vector2 swordCenter = (Vector2)transform.position
            + facingDirection * (swordLength * 0.5f + 0.1f);

        Vector2 boxSize;
        if (facingDirection.x != 0f)
            boxSize = new Vector2(swordLength, swordWidth);
        else
            boxSize = new Vector2(swordWidth, swordLength);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(swordCenter, boxSize);
    }
}
