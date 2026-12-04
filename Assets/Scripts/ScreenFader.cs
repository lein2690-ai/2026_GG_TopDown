using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal; // 2D Light 제어를 위해 필수

public class ScreenFader : MonoBehaviour
{
    [Header("1. 눈 감음 (Fade) 설정")]
    public CanvasGroup fadePanel;      // 인스펙터에서 FadePanel 연결
    public float fadeDuration = 1.5f;  // 눈 감고 뜨는 데 걸리는 시간 (초)

    [Header("2. 능력 빛 효과 설정")]
    public Light2D skillLight;             // Player 자식으로 만든 SkillLight 연결
    public float maxLightIntensity = 3.0f; // 최대 빛 밝기
    public float lightDuration = 1.5f;     // 빛이 켜지는 시간

    [Header("3. 연출 대기 및 이벤트 설정")]
    public float blackScreenWaitTime = 60f; // 눈 감고 유지할 시간 (60초 = 1분)
    public UnityEvent onEyesClosed;         // 눈을 완전히 감았을 때 실행 (나레이션 시작)
    public UnityEvent onEyesOpened;         // 눈을 뜨기 시작할 때 실행 (문 잠금)

    // [기능 1] 눈만 감고 유지할 때 호출
    public void CloseEyes()
    {
        StartCoroutine(Fade(0f, 1f));
    }

    // [기능 2] 빛 효과 없이 단순 눈 감음 -> 대기 -> 눈 뜸만 실행할 때 호출
    public void StartEyeSequence()
    {
        StartCoroutine(EyeSequenceRoutine());
    }

    // [기능 3] 빛 효과 -> 눈 감음 -> 나레이션 -> 문 잠금 -> 눈 뜸 전체 컷신 실행 (추천)
    public void StartSkillCutscene()
    {
        StartCoroutine(SkillCutsceneRoutine());
    }

    // 나레이션 대화가 끝났을 때 대기 시간을 즉시 끝내고 눈을 뜨게 하는 함수
    public void EndCutsceneAndOpenEyes()
    {
        StopAllCoroutines();
        StartCoroutine(OpenEyesRoutine());
    }

    // 단순 눈 감음/뜸 코루틴
    IEnumerator EyeSequenceRoutine()
    {
        yield return StartCoroutine(Fade(0f, 1f));
        yield return new WaitForSeconds(2.0f);
        yield return StartCoroutine(Fade(1f, 0f));
    }

    // 전체 컷신 코루틴
    IEnumerator SkillCutsceneRoutine()
    {
        // 1단계: 능력 빛 효과 서서히 켜기
        if (skillLight != null)
        {
            yield return StartCoroutine(ChangeLight(0f, maxLightIntensity, lightDuration));
        }

        // 2단계: 눈 감기 (투명도 0 -> 1)
        yield return StartCoroutine(Fade(0f, 1f));

        // 3단계: 눈 감은 상태에서 나레이션 시작 이벤트 호출
        onEyesClosed?.Invoke();

        // 4단계: 지정된 시간(1~2분) 동안 눈 감은 상태 유지
        yield return new WaitForSeconds(blackScreenWaitTime);

        // 5단계: 빛 끄기 + 문 잠금 + 서서히 눈 뜨기
        yield return StartCoroutine(OpenEyesRoutine());
    }

    // 눈 뜨기 마무리 공통 코루틴
    IEnumerator OpenEyesRoutine()
    {
        if (skillLight != null) skillLight.intensity = 0f;
        onEyesOpened?.Invoke();
        yield return StartCoroutine(Fade(1f, 0f));
    }

    // 투명도를 부드럽게 바꿔주는 공통 코루틴
    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = endAlpha;
    }

    // 빛 밝기를 부드럽게 바꿔주는 공통 코루틴
    IEnumerator ChangeLight(float startInt, float endInt, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            skillLight.intensity = Mathf.Lerp(startInt, endInt, elapsed / duration);
            yield return null;
        }
        skillLight.intensity = endInt;
    }
}
