using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownPlayer : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float frameTime = 0.15f;
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
    public DialogueBox dialogueBox;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        if (moveInput != Vector2.zero)
        {
            facingDir = moveInput;
        }
    }

    void Update()
    {
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            moveInput = Vector2.zero;
        }

        if (facingDir.y > 0) { currentSprites = upSprites; }
        else if (facingDir.y < 0) { currentSprites = downSprites; }
        else if (facingDir.x < 0) { currentSprites = leftSprites; }
        else { currentSprites = rightSprites; }

        if (moveInput != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;
            if (frameTimer <= 0f)
            {
                if (currentSprites != null && currentSprites.Length > 0)
                {
                    frameTimer = frameTime;
                    frameIndex += 1;
                    if (frameIndex >= currentSprites.Length) { frameIndex = 0; }
                }
            }
        }
        else
        {
            frameIndex = 0;
        }

        if (currentSprites != null && currentSprites.Length > 0 && sr != null)
        {
            sr.sprite = currentSprites[frameIndex];
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }

    public void Teleport(Transform targetPoint)
    {
        if (targetPoint != null)
        {
            moveInput = Vector2.zero;
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = targetPoint.position;
            }

            transform.position = targetPoint.position;
            Physics2D.SyncTransforms();
        }
    }
}