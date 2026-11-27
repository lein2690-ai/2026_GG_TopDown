using UnityEngine;
[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea] public string text;
    public Sprite portrait;
    public Vector2 portraitSize = new Vector2(300, 1000);
}
