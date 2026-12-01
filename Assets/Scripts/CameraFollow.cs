using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // 따라다닐 플레이어
    public GameObject dialogueBox;    // 대화창 UI (Canvas > DialoguePanel)
    
    public float smoothSpeed = 5f;    // 카메라 이동 속도 (높을수록 빠름)
    public float talkOffsetY = 1f;  // 대화할 때 카메라가 위로 올라갈 높이

    void LateUpdate()
    {
        if (player == null) return;

        // 기본 목표 위치 (플레이어 위치 + 기존 카메라 Z값 유지)
        Vector3 targetPos = new Vector3(player.position.x, player.position.y, transform.position.z);

        // 대화창이 활성화(켜져) 되어 있으면 위쪽으로 시점 이동
        if (dialogueBox != null && dialogueBox.activeSelf)
        {
            targetPos.y += talkOffsetY;
        }

        // 현재 위치에서 목표 위치로 부드럽게 이동
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
    // LateUpdate() 대신 FixedUpdate()로 변경
void FixedUpdate()
{
    if (player == null) return;

    Vector3 targetPos = new Vector3(player.position.x, player.position.y, transform.position.z);

    if (dialogueBox != null && dialogueBox.activeSelf)
    {
        targetPos.y += talkOffsetY;
    }

    transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.fixedDeltaTime);
}

}
