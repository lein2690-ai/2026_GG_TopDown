using System.Collections;
using UnityEngine;
using TMPro; // TextMeshPro를 사용하기 위해 필수

public class TypewriterEffect : MonoBehaviour
{
    [Header("타자 속도 설정")]
    [SerializeField] private float typingSpeed = 0.08f; // 글자당 대기 시간 (작을수록 빠름)

    private TMP_Text textComponent;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        // 오브젝트가 활성화될 때마다 타자 효과 시작
        StartTyping(textComponent.text);
    }

    public void StartTyping(string textToType)
    {
        StopAllCoroutines();
        StartCoroutine(TypeTextRoutine(textToType));
    }

    private IEnumerator TypeTextRoutine(string textToType)
    {
        textComponent.text = textToType;
        textComponent.ForceMeshUpdate(); // 전체 글자 수를 정확히 계산하기 위해 강제 업데이트

        int totalCharacters = textComponent.textInfo.characterCount;
        textComponent.maxVisibleCharacters = 0; // 처음에는 글자를 0개만 보이게 설정

        for (int i = 0; i <= totalCharacters; i++)
        {
            textComponent.maxVisibleCharacters = i; // 한 글자씩 보이게 증가
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
