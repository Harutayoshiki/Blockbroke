using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject blockPrefab;   // 配置するブロック
    public int rows = 5;             // 行数
    public int columns = 10;         // 列数
    public float spacingX = 1.1f;    // X方向の間隔
    public float spacingY = 0.6f;    // Y方向の間隔
    public Vector2 startPos = new Vector2(-5f, 3f); // 左上開始位置

    private BlockManager blockManager;

    void Start()
    {
        // シーン内の BlockManager を取得
        blockManager = FindObjectOfType<BlockManager>();

        SpawnBlocks();
    }

    void SpawnBlocks()
    {
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                Vector2 pos = new Vector2(
                    startPos.x + x * spacingX,
                    startPos.y - y * spacingY
                );

                // ブロックを生成
                GameObject block = Instantiate(blockPrefab, pos, Quaternion.identity);

                // ブロック数を1つ追加
                if (blockManager != null)
                {
                    blockManager.RegisterBlock();
                }
            }
        }
    }
}
