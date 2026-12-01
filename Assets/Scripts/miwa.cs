
using UnityEngine;

public class miwa : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 startPosition;
    private float startGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        startPosition = rb.position;
        startGravity = rb.gravityScale;
    }

    public void ResetGround()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.position = startPosition;
        rb.rotation = 0f;

        rb.gravityScale = startGravity;
    }
}
