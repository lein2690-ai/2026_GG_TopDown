using UnityEngine;
using TMPro; // TextMeshPro를 쓰기 위해 필요

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance; // 어디서든 부를 수 있게 싱글톤화

    public GameObject dialoguePanel; // 1단계에서 만든 대화창 패널
    public TextMeshProUGUI dialogueText; // 1단계에서 만든 텍스트

    private string[] currentSentences;
    private int index = 0;
    private bool isTalking = false;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // 대화 중일 때 스페이스바를 누르면 다음 대사로 넘어감
        if (isTalking && Input.GetKeyDown(KeyCode.Space))
        {
            NextSentence();
        }
    }

    // 트리거에서 호출할 함수
    public void StartDialogue(string[] sentences)
    {
        currentSentences = sentences;
        index = 0;
        isTalking = true;

        dialoguePanel.SetActive(true); // 대화창 켜기
        dialogueText.text = currentSentences[index]; // 첫 대사 출력
    }

    void NextSentence()
    {
        index++;
        if (index < currentSentences.Length)
        {
            dialogueText.text = currentSentences[index]; // 다음 대사 출력
        }
        else
        {
            // 대사가 모두 끝나면 대화창 끄기
            isTalking = false;
            dialoguePanel.SetActive(false);
        }
    }
}
