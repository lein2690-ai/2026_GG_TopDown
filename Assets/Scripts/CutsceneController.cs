using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [Header("카메라 설정")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform cameraPoint1; // 1번 사진 위치 (통로 입구/벽면)
    [SerializeField] private Transform cameraPoint2; // 2번 사진 위치 (중앙 캐릭터들)
    [SerializeField] private float cameraMoveSpeed = 3f;

    [Header("플레이어 자동 이동 설정")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform playerTargetPos; // 플레이어가 걸어 들어올 목표 위치
    [SerializeField] private float playerMoveSpeed = 2f;
    [SerializeField] private Behaviour playerMovementScript; // 조작 스크립트 비활성화용

    [Header("숨겨진 캐릭터들 (2번 위치)")]
    [SerializeField] private GameObject[] hiddenCharacters;

    [Header("트리거 설정")]
    [SerializeField] private string playerTag = "Player";
    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTriggered) return;
        if (!other.CompareTag(playerTag)) return;

        isTriggered = true;
        StartCoroutine(PlayCutsceneRoutine());
    }

    private IEnumerator PlayCutsceneRoutine()
    {
        // 1. 플레이어 이동 입력을 차단합니다.
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        // 2. 초기 카메라 위치를 1번 사진 포인트로 설정합니다.
        if (mainCamera != null && cameraPoint1 != null)
        {
            mainCamera.transform.position = new Vector3(
                cameraPoint1.position.x,
                cameraPoint1.position.y,
                mainCamera.transform.position.z
            );
        }

        // 3. 2번 사진 위치에 있던 숨겨진 캐릭터들을 등장시킵니다.
        foreach (GameObject character in hiddenCharacters)
        {
            if (character != null) character.SetActive(true);
        }

        // 4. 카메라를 2번 사진 위치로 부드럽게 이동시킵니다.
        Vector3 targetCamPos = new Vector3(
            cameraPoint2.position.x,
            cameraPoint2.position.y,
            mainCamera.transform.position.z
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

        // 5. 플레이어가 2번 화면 영역 안의 지정된 위치까지 걸어 들어옵니다.
        if (playerTransform != null && playerTargetPos != null)
        {
            while (Vector3.Distance(playerTransform.position, playerTargetPos.position) > 0.05f)
            {
                playerTransform.position = Vector3.MoveTowards(
                    playerTransform.position,
                    playerTargetPos.position,
                    playerMoveSpeed * Time.deltaTime
                );
                yield return null;
            }
            playerTransform.position = playerTargetPos.position;
        }

        // 6. 이동 완결 후 대사창을 실행시킵니다.
        // 기존 작성해 두신 대사 시작 메서드(예: talkTrigger.StartTalk() 또는 dialogueBox.Open())를 연동하세요.
        ShowDialogue();
    }

    private void ShowDialogue()
    {
        // 대사창 호출 코드 연결 영역
    }
}