using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    [Header("상호작용 잠금 설정")]
    public bool isUnlocked = true; // 체크되어 있으면 바로 대화 가능, 해제되어 있으면 잠금 상태

    public DialogueLine[] lines;
    public string choice1;
    public string choice2;
    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public UnityEvent onTalkEnd;

    [Header("BGM 설정")]
    public AudioClip talkBGM;         // 이 대화에서 틀 노래
    public AudioSource oldBGM;        // 기존에 나오던 BGM 오브젝트 (끄기 위함)
    public int bgmStartLineIndex = 0; // 노래가 시작될 대사 줄 번호 (0부터 시작)

    // 외부 이벤트(OnTalkEnd 등)에서 호출해 잠금을 해제할 함수
    public void Unlock()
    {
        isUnlocked = true;
    }

    public void Say()
    {
        if (this == null || dialogueBox == null || !isUnlocked) return;

        dialogueBox.Open(this);
        dialogueBox.onDialogueEnd = onTalkEnd;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 잠겨있으면(isUnlocked == false) 프롬프트도 안 뜨고 대화 대상 등록도 안 함
        if (!isUnlocked || other == null || !other.CompareTag("Player")) return;

        if (prompt != null)
        {
            prompt.SetActive(true);
        }

        if (dialogueBox != null)
        {
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == null || !other.CompareTag("Player")) return;

        if (prompt != null)
        {
            prompt.SetActive(false);
        }

        if (dialogueBox != null && dialogueBox.nearTalk == this)
        {
            dialogueBox.nearTalk = null;
        }
    }

    void OnDestroy()
    {
        if (dialogueBox != null && dialogueBox.nearTalk == this)
        {
            dialogueBox.nearTalk = null;
        }
    }
}
