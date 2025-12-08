using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 8f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 初期方向をランダムに決定
        Vector2 dir = new Vector2(Random.Range(-1f, 1f), 1f).normalized;

        // 初速を与える（これだけでずっと動く）
        rb.linearVelocity = dir * speed;
    }

    void FixedUpdate()
    {
        // 速度が変わっても一定に戻す（安定性向上のため）
        rb.linearVelocity = rb.linearVelocity.normalized * speed;
    }
    void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Paddle"))
    {
        float hitPoint = transform.position.x - collision.transform.position.x;
        float paddleWidth = collision.collider.bounds.size.x;

        float directionX = hitPoint / (paddleWidth / 2f);

        // 新しい方向をセット
        Vector2 newDir = new Vector2(directionX, 1f).normalized;
        rb.linearVelocity = newDir * speed;
    }
}

}
