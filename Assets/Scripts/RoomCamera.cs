using UnityEngine;
using System.Collections;

/// <summary>
/// 젤다 1 스타일 룸 카메라.
/// 월드를 고정 크기 "방"으로 나누고, 플레이어가 경계를 넘으면 화면이 슬라이드 전환.
/// </summary>
public class RoomCamera : MonoBehaviour
{
    [Header("룸 크기 (월드 유닛)")]
    public float roomWidth = 16f;
    public float roomHeight = 10f;

    [Header("전환 설정")]
    public float transitionSpeed = 8f;

    [Header("참조")]
    public Transform player;

    private Vector3 targetPosition;
    private bool isTransitioning;
    private PlayerController playerController;

    void Start()
    {
        if (player != null)
            playerController = player.GetComponent<PlayerController>();

        // 시작 시 플레이어가 있는 방으로 카메라 즉시 이동
        SnapToRoom();
    }

    void LateUpdate()
    {
        if (player == null || isTransitioning) return;

        // 플레이어가 현재 방 경계를 벗어났는지 체크
        Vector3 currentRoom = GetRoomPosition(transform.position);
        Vector3 playerRoom = GetRoomPosition(player.position);

        if (currentRoom != playerRoom)
        {
            // 룸 전환 시작
            StartCoroutine(RoomTransition(playerRoom));
        }
    }

    /// <summary>
    /// 월드 좌표를 방 좌표로 변환 (방 중심점 반환)
    /// </summary>
    Vector3 GetRoomPosition(Vector3 worldPos)
    {
        float roomX = Mathf.Floor(worldPos.x / roomWidth) * roomWidth + roomWidth * 0.5f;
        float roomY = Mathf.Floor(worldPos.y / roomHeight) * roomHeight + roomHeight * 0.5f;
        return new Vector3(roomX, roomY, -10f);
    }

    /// <summary>
    /// 카메라를 현재 플레이어 위치의 방으로 즉시 이동
    /// </summary>
    void SnapToRoom()
    {
        if (player == null) return;
        transform.position = GetRoomPosition(player.position);
    }

    /// <summary>
    /// 부드러운 룸 전환 코루틴
    /// </summary>
    IEnumerator RoomTransition(Vector3 newRoomPos)
    {
        isTransitioning = true;

        // 플레이어 입력 잠금
        if (playerController != null)
            playerController.SetInputLock(true);

        Vector3 startPos = transform.position;
        float elapsed = 0f;
        float duration = 1f / transitionSpeed * 4f; // 전환 시간

        // 플레이어도 새 방 안쪽으로 살짝 밀어넣기
        Vector2 pushDirection = ((Vector2)(newRoomPos - startPos)).normalized;
        Vector3 playerTargetPos = player.position + (Vector3)(pushDirection * 1.5f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            transform.position = Vector3.Lerp(startPos, newRoomPos, t);
            player.position = Vector3.Lerp(player.position, playerTargetPos,
                Time.deltaTime * transitionSpeed);

            yield return null;
        }

        transform.position = newRoomPos;

        // 플레이어 입력 잠금 해제
        if (playerController != null)
            playerController.SetInputLock(false);

        isTransitioning = false;
    }
}
