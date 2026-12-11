using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환 감지를 위해 추가

public class BGMManager : MonoBehaviour
{
    public static BGMManager instance;
    private AudioSource audioSource;

    [Header("자동 정지 설정")]
    [Tooltip("이 이름의 씬으로 이동하면 노래를 자동으로 끕니다.")]
    public string titleSceneName = "TitleScene";

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    // 씬이 로드될 때마다 실행되는 이벤트 연결
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 새로운 씬이 열릴 때마다 자동으로 호출되는 함수
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 열린 씬의 이름이 설정한 타이틀 씬 이름과 같다면 노래 정지
        if (scene.name == titleSceneName)
        {
            StopBGM();
        }
    }

    // 기존 BGM을 페이드 아웃으로 끄고 새 노래를 재생하는 함수
    public void FadeOutAndPlay(AudioSource oldBGM, AudioClip newClip, float fadeDuration = 1.5f)
    {
        StartCoroutine(FadeOutRoutine(oldBGM, newClip, fadeDuration));
    }

    private IEnumerator FadeOutRoutine(AudioSource oldBGM, AudioClip newClip, float duration)
    {
        if (oldBGM != null && oldBGM.isPlaying)
        {
            float startVolume = oldBGM.volume;
            float timer = 0f;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                oldBGM.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
                yield return null;
            }

            oldBGM.Stop();
            oldBGM.volume = startVolume;
        }

        PlayBGM(newClip);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (audioSource.clip == clip && audioSource.isPlaying)
            return;

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    // 엔딩 이후 노래를 정지할 때 호출할 함수
    public void StopBGM()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
    }
}
