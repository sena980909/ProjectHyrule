using UnityEngine;

/// <summary>
/// 슬라임: 랜덤 방향으로 1초 이동 -> 1초 정지 패턴 반복.
/// </summary>
public class EnemySlime : EnemyBase
{
    [Header("슬라임 설정")]
    public float moveSpeed = 1.5f;
    public float moveDuration = 1f;
    public float idleDuration = 1f;

    private float stateTimer;
    private bool isMoving;
    private Vector2 moveDirection;

    protected override void Start()
    {
        base.Start();
        PickRandomDirection();
        stateTimer = moveDuration;
        isMoving = true;
    }

    protected override void EnemyBehavior()
    {
        stateTimer -= Time.fixedDeltaTime;

        if (stateTimer <= 0f)
        {
            if (isMoving)
            {
                // 이동 끝 -> 대기
                isMoving = false;
                stateTimer = idleDuration;
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                // 대기 끝 -> 새 방향으로 이동
                isMoving = true;
                stateTimer = moveDuration;
                PickRandomDirection();
            }
        }

        if (isMoving)
            rb.linearVelocity = moveDirection * moveSpeed;
    }

    void PickRandomDirection()
    {
        // 4방향 중 랜덤 선택 (젤다 느낌)
        int dir = Random.Range(0, 4);
        switch (dir)
        {
            case 0: moveDirection = Vector2.up; break;
            case 1: moveDirection = Vector2.down; break;
            case 2: moveDirection = Vector2.left; break;
            case 3: moveDirection = Vector2.right; break;
        }
    }
}
