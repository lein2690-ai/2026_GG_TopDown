using UnityEngine;

public class BGMTrigger : MonoBehaviour
{
    public AudioClip targetBGM; // 재생할 노래를 넣을 칸
    private bool isPlayed = false; // 중복 실행 방지

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 이미 재생했거나, 부딪힌 대상이 Player가 아니면 무시
        if (isPlayed || !collision.CompareTag("Player"))
            return;

        isPlayed = true;
        BGMManager.instance.PlayBGM(targetBGM);
    }
}
