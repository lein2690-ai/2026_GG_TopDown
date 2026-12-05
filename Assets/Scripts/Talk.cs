using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;
    public string choice1;
    public string choice2;
    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public UnityEvent onTalkEnd;

    public void Say()
    {
        if (this == null || dialogueBox == null) return;

        dialogueBox.Open(this);
        dialogueBox.onDialogueEnd = onTalkEnd;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || !other.CompareTag("Player")) return;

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