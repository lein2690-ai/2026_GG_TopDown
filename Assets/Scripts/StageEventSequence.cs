using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StageEventSequence : MonoBehaviour
{
    [Header("핵심 참조")]
    public DialogueBox dialogueBox;
    public CameraFollow cameraFollow;
    public Transform player;
    public Transform cameraFocusTarget; // 3번 위치 카메라 목표 지점

    [Header("대화 데이터 (Talk)")]
    public Talk introTalk; // 1번->3번 카메라 이동 후 첫 대사
    public Talk mainTalk;  // 3번 영역 도착 후 본 대화

    [Header("2번 경로 이동 설정")]
    public List<Transform> waypoints = new List<Transform>();
    public float runSpeed = 5.5f;

    [Header("외부 컴포넌트 제어(선택)")]
    public Behaviour playerMoveScript; // 평소 플레이어 이동 스크립트

    [Header("화면 암전 (Fade Out) 설정")]
    public Image fadeImage;          // Canvas 아래 FadePanel 또는 ScreenFader의 Image
    public float fadeDuration = 1.5f; // 검은 화면으로 전환되는 시간(초)

    [Header("다음 씬")]
    public string nextSceneName;

    private bool introStarted = false;
    private bool mainTalkStarted = false;
    private TopDownPlayer cachedTopDownPlayer;
    private SpriteRenderer playerSr;
    private Rigidbody2D playerRb;

    private void Awake()
    {
        if (player != null)
        {
            playerSr = player.GetComponent<SpriteRenderer>();
            if (playerSr == null) playerSr = player.GetComponentInChildren<SpriteRenderer>();

            playerRb = player.GetComponent<Rigidbody2D>();
            cachedTopDownPlayer = player.GetComponent<TopDownPlayer>();
        }

        if (cachedTopDownPlayer == null && playerMoveScript is TopDownPlayer td)
        {
            cachedTopDownPlayer = td;
        }

        // 씬 시작 시 페이드 이미지가 있으면 투명하게 초기화
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (introStarted) return;
        if (!other.CompareTag("Player")) return;

        introStarted = true;
        StartCoroutine(RunSequence());
    }

    public void TriggerMainTalkFromZone()
    {
        if (mainTalkStarted) return;
        mainTalkStarted = true;
        StartCoroutine(RunMainTalkAndNextScene());
    }

    private IEnumerator RunSequence()
    {
        // 1. 플레이어 조작 정지
        SetPlayerControlEnabled(false);

        // 2. 메인카메라를 3번 위치로 이동
        cameraFollow.SetCustomTarget(cameraFocusTarget.position);
        yield return new WaitUntil(() =>
            Vector2.Distance(cameraFollow.transform.position, cameraFocusTarget.position) < 0.1f
        );

        // 3. 첫 대사창 열기 및 종료 대기
        yield return StartCoroutine(PlayTalkAndWait(introTalk));

        // 4. 메인카메라를 플레이어에게 복귀
        cameraFollow.ClearCustomTarget();
        yield return new WaitUntil(() =>
            Vector2.Distance(cameraFollow.transform.position, player.position) < 0.15f
        );

        // 5. 2번 경로를 따라 플레이어 이동 + 스프라이트 걷기 재생
        yield return StartCoroutine(MoveAlongWaypoints());
    }

    private IEnumerator MoveAlongWaypoints()
    {
        float frameTimer = 0f;
        int frameIndex = 0;
        bool movingLeft = true;

        foreach (Transform wp in waypoints)
        {
            if (wp == null) continue;

            float dirX = wp.position.x - player.position.x;
            if (Mathf.Abs(dirX) > 0.01f)
            {
                movingLeft = dirX < 0f;
            }

            Vector3 target = new Vector3(wp.position.x, wp.position.y, player.position.z);
            while (Vector2.Distance(player.position, target) > 0.05f)
            {
                float stepDirX = target.x - player.position.x;
                if (Mathf.Abs(stepDirX) > 0.01f)
                {
                    movingLeft = stepDirX < 0f;
                }

                player.position = Vector3.MoveTowards(player.position, target, runSpeed * Time.deltaTime);
                StepWalkSprite(movingLeft, ref frameTimer, ref frameIndex);
                yield return null;
            }

            player.position = target;
        }

        // 이동 종료 시 기본 스프라이트 정지
        Sprite[] frames = GetWalkFrames(movingLeft);
        if (playerSr != null && frames != null && frames.Length > 0 && frames[0] != null)
        {
            playerSr.sprite = frames[0];
        }
    }

    private void StepWalkSprite(bool movingLeft, ref float frameTimer, ref int frameIndex)
    {
        if (playerSr == null) return;

        Sprite[] frames = GetWalkFrames(movingLeft);
        if (frames == null || frames.Length == 0) return;

        float interval = cachedTopDownPlayer != null ? Mathf.Max(0.01f, cachedTopDownPlayer.frameTime) : 0.15f;
        frameTimer += Time.deltaTime;
        if (frameTimer >= interval)
        {
            frameTimer -= interval;
            frameIndex = (frameIndex + 1) % frames.Length;
        }

        if (frames[frameIndex] != null)
        {
            playerSr.sprite = frames[frameIndex];
        }
    }

    private Sprite[] GetWalkFrames(bool movingLeft)
    {
        if (cachedTopDownPlayer == null) return null;
        return movingLeft ? cachedTopDownPlayer.leftSprites : cachedTopDownPlayer.rightSprites;
    }

    private void SetPlayerControlEnabled(bool enabled)
    {
        if (!enabled && playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
        }

        if (playerMoveScript != null)
        {
            playerMoveScript.enabled = enabled;
        }
    }

    private IEnumerator RunMainTalkAndNextScene()
    {
        SetPlayerControlEnabled(false);

        // 1. 대화 진행 및 종료 대기
        yield return StartCoroutine(PlayTalkAndWait(mainTalk));

        // 2. 대화 종료 후 화면을 검게 전환 (Fade Out)
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            float timer = 0f;
            Color color = fadeImage.color;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                color.a = Mathf.Clamp01(timer / fadeDuration);
                fadeImage.color = color;
                yield return null;
            }

            color.a = 1f;
            fadeImage.color = color;
        }

        // 3. 암전이 완료된 후 다음 씬으로 전환
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private IEnumerator PlayTalkAndWait(Talk talkData)
    {
        if (talkData == null || dialogueBox == null) yield break;

        dialogueBox.Open(talkData);

        // DialogueBox가 열려 있는 동안 대기
        yield return new WaitUntil(() => !dialogueBox.IsDialogueActive);
    }
}