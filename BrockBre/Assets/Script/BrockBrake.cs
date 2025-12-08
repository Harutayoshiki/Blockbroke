using UnityEngine;

public class Block : MonoBehaviour
{
    private BlockManager manager;

    void Start()
    {
        // シーン内の BlockManager を取得
        manager = FindObjectOfType<BlockManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ball"))
        {
            manager.BlockDestroyed();  // ← ブロック破壊を報告
            Destroy(gameObject);       // ← 自分を壊す
        }
    }
}
