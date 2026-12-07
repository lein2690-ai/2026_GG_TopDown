using System.Collections;
using UnityEngine;

public class CameraMoveCutscene : MonoBehaviour
{
    [Header("카메라 이동 설정")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform cameraPoint3; // 3번 사진 위치 (두 캐릭터가 보이는 곳)
    [SerializeField] private float cameraMoveSpeed = 3f;
    [SerializeField] private Behaviour cameraFollowScript; // 기존 카메라 추적/흔들림 스크립트 (있으면 연결)

    [Header("플레이어 이동 설정")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform playerTargetPos2; // 2번 사진처럼 캐릭터가 다가갈 위치
    [SerializeField] private float playerMoveSpeed = 2.5f;
    [SerializeField] private Behaviour playerMovementScript; // 플레이어 조작 스크립트 (있으면 연결)

    [Header("대사창 연결")]
    [SerializeField] private DialogueBox dialogueBox;
    [SerializeField] private Talk firstTalk;  // 1. 카메라가 3번으로 이동한 뒤 뜰 대사
    [SerializeField] private Talk secondTalk; // 2. 플레이어가 2번 위치로 이동한 뒤 뜰 대사

    [Header("트리거 설정")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool playOnce = true;

    private bool hasPlayed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (playOnce && hasPlayed) return;
        if (!other.CompareTag(playerTag)) return;

        hasPlayed = true;
        StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        // 1. 기존 카메라 추적 및 플레이어 조작 잠금
        if (cameraFollowScript != null)
            cameraFollowScript.enabled = false;

        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        Rigidbody2D rb = playerTransform != null ? playerTransform.GetComponent<Rigidbody2D>() : null;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        // 2. 1번 화면 상태에서 3번 화면 위치로 메인 카메라 이동
        if (mainCamera != null && cameraPoint3 != null)
        {
            float zPos = mainCamera.transform.position.z;
            Vector3 targetCamPos = new Vector3(
                cameraPoint3.position.x,
                cameraPoint3.position.y,
                zPos
            );

            while (Vector3.Distance(mainCamera.transform.position, targetCamPos) > 0.05f)
            {
                mainCamera.transform.position = Vector3.MoveTowards(
                    mainCamera.transform.position,
                    targetCamPos,
                    cameraMoveSpeed * Time.deltaTime
                );
                yield return null;
            }
            mainCamera.transform.position = targetCamPos;
        }

        // 3. 첫 번째 대사창 띄우고 끝날 때까지 대기
        if (dialogueBox != null && firstTalk != null)
        {
            dialogueBox.Open(firstTalk);
            yield return new WaitUntil(() => !dialogueBox.isOpen);
        }

        // 4. 키보드 입력 없이 플레이어가 2번 사진 위치로 자동 이동
        if (playerTransform != null && playerTargetPos2 != null)
        {
            while (Vector3.Distance(playerTransform.position, playerTargetPos2.position) > 0.05f)
            {
                if (rb != null)
                    rb.linearVelocity = Vector2.zero;

                playerTransform.position = Vector3.MoveTowards(
                    playerTransform.position,
                    playerTargetPos2.position,
                    playerMoveSpeed * Time.deltaTime
                );
                yield return null;
            }
            playerTransform.position = playerTargetPos2.position;
        }

        // 5. 두 번째 대사창 띄우고 끝날 때까지 대기
        if (dialogueBox != null && secondTalk != null)
        {
            dialogueBox.Open(secondTalk);
            yield return new WaitUntil(() => !dialogueBox.isOpen);
        }

        // 6. 연출 종료 후 조작 및 카메라 추적 복구 (필요 시)
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        if (cameraFollowScript != null)
            cameraFollowScript.enabled = true;
    }
}