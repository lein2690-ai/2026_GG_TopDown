using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("기존 문 설정")]
    public Transform target;          // 문 열렸을 때 이동할 위치
    public GameObject prompt;         // 상호작용 안내 UI (E키 등)
    public DialogueBox dialogueBox;   // 대화창 매니저
    public int needKeys = 0;          // 평소 필요한 열쇠 개수 (평소엔 0)
    public Talk lockedTalk;           // 잠겼을 때 출력할 대사 ("문이 잠겨있다" 등)

    [Header("컷신 이후 잠금 설정")]
    public int lockedNeedKeys = 1;    // 컷신 후 문이 잠겼을 때 필요한 열쇠 개수 (기본 1개)

    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            if (prompt != null) prompt.SetActive(true);
            if (dialogueBox != null) dialogueBox.nearDoor = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null) prompt.SetActive(false);
            if (dialogueBox != null) dialogueBox.nearDoor = null;
        }
    }

    // 1. 눈 뜰 때(On Eyes Opened) 호출되어 문을 잠그는 함수
    public void LockDoor()
    {
        needKeys = lockedNeedKeys; // 필요 열쇠 개수를 1개(lockedNeedKeys)로 변경해 문을 잠금
        Debug.Log($"문이 잠겼습니다! 필요한 열쇠: {needKeys}개");
    }

    // 2. 플레이어가 문 앞에서 상호작용할 때 기존 DialogueBox에서 호출하는 함수
    public void Use()
    {
        if (player == null) return;

        Inventory inventory = player.GetComponent<Inventory>();
        if (inventory != null && inventory.keys >= needKeys)
        {
            // 열쇠가 충분하면 문이 열리고 목표 위치(target)로 이동!
            if (target != null)
            {
                player.position = target.position;
            }
        }
        else
        {
            // 열쇠가 부족하면 잠김 대사 출력!
            if (lockedTalk != null) lockedTalk.Say();
        }
    }
}
