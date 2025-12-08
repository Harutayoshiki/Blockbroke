using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class BlockManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI blockText;
    private int blockCount = 0;

    void Start()
    {
        UpdateText();
    }


    public void RegisterBlock()
    {
        blockCount++;
        UpdateText();
    }

    public void BlockDestroyed()
    {
        blockCount--;
        UpdateText();
    }

    private void UpdateText()
    {
        blockText.text = "Block: " + blockCount;
    }
    void Update()
    {
        if (blockCount<=0)
        {
            Debug.Log("GameClear");
        }
    } 
}
