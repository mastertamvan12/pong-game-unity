using UnityEngine;

public class Opponent : MonoBehaviour
{
    [SerializeField] float followSpeed = 4f;
    [SerializeField] float yOffset = 0f;

    PongBall ball;
    Rigidbody2D rb;

    void Start()
    {
        ball = FindFirstObjectByType<PongBall>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (ball == null)
        {
            ball = FindFirstObjectByType<PongBall>();
        }
    }

    void FixedUpdate()
    {
        if (ball == null) return;

        float targetY = ball.transform.position.y + yOffset;

        Vector2 targetPosition = new Vector2(rb.position.x, targetY);
        Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, followSpeed * Time.fixedDeltaTime);

        rb.MovePosition(newPosition);
    }
}