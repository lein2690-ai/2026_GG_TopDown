using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("대화 내용")]
    [TextArea(3, 5)]
    public string[] sentences; // 인스펙터에서 대사 입력

    private bool hasTriggered = false; // 중복 실행 방지

    // 3D 게임 기준 (2D 게임이면 OnTriggerEnter2D(Collider2D other) 사용)
    private void OnTriggerEnter(Collider other)
    {
        // 이미 실행됐거나, 들어온 오브젝트가 Player가 아니면 무시
        if (hasTriggered || !other.CompareTag("Player")) return;

        hasTriggered = true;
        StartDialogue();
    }

    private void StartDialogue()
    {
        // 여기에 본인이 만든 대화 매니저(UI 출력 등) 호출 코드를 넣으세요.
        Debug.Log("대화 시작: " + sentences[0]);
        
        // 예시: DialogueManager.instance.StartDialogue(sentences);
    }
}
