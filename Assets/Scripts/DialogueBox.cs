using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;
    public bool isOpen = false;
    public Talk nearTalk;
    public Door nearDoor;   // 추가
    public Image portraitImage;
    private Talk current;
    private int index = 0;
    private bool choosing = false;
    public UnityEvent onDialogueEnd;
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame) { Choose(1); }
            else if (kb.digit2Key.wasPressedThisFrame) { Choose(2); }
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen) { Next(); }
            else if (nearTalk != null) { Open(nearTalk); }
            else if (nearDoor != null) { nearDoor.Use(); }   // 추가

        }
    }
    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;
        panel.SetActive(true);
        ShowLine();
    }
    void ShowLine()
    {
        nameText.text = current.lines[index].speaker;
        bodyText.text = current.lines[index].text;
        bool last = index == current.lines.Length - 1;
        if (last && current.choice1 != "") { ShowChoices(); }
        Sprite face = current.lines[index].portrait;   // 추가
        portraitImage.sprite = face;   // 추가
        portraitImage.gameObject.SetActive(face != null);   // 추가
        {
            // 추가: 설정한 크기로 UI 사이즈 변경
            portraitImage.rectTransform.sizeDelta = current.lines[index].portraitSize;
        }

    }
    void Next()
    {
        index += 1;
        if (index < current.lines.Length) { ShowLine(); }
        else { Close(); }
    }
    void ShowChoices()
    {
        choosing = true;
        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;
        choicePanel.SetActive(true);
    }
    void Choose(int number)
    {
        Talk chosen = current;
        Close();
        if (number == 1) { chosen.onChoice1.Invoke(); }
        else { chosen.onChoice2.Invoke(); }
    }
    void Close()
    {
        choosing = false;
        isOpen = false;
        panel.SetActive(false);
        choicePanel.SetActive(false);
        onDialogueEnd?.Invoke();
        onDialogueEnd = null; // 다음 대화에 영향을 주지 않도록 초기화
    }
}
