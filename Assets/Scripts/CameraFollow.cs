using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // 따라다닐 플레이어
    public GameObject dialogueBox;    // 대화창 UI (Canvas > DialoguePanel)

    public float smoothSpeed = 5f;    // 카메라 이동 속도
    public float talkOffsetY = 1f;    // 대화할 때 카메라가 위로 올라갈 높이

    [HideInInspector] public bool useCustomTarget = false;
    [HideInInspector] public Vector3 customTargetPos;

    void LateUpdate()
    {
        if (useCustomTarget)
        {
            transform.position = Vector3.Lerp(transform.position, customTargetPos, smoothSpeed * Time.deltaTime);
            return;
        }

        if (player == null) return;

        Vector3 targetPos = new Vector3(player.position.x, player.position.y, transform.position.z);

        if (dialogueBox != null && dialogueBox.activeSelf)
        {
            targetPos.y += talkOffsetY;
        }

        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }

    public void SetCustomTarget(Vector2 worldPos)
    {
        useCustomTarget = true;
        customTargetPos = new Vector3(worldPos.x, worldPos.y, transform.position.z);
    }

    public void ClearCustomTarget()
    {
        useCustomTarget = false;
    }
}