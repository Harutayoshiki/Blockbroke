using UnityEngine;
using TMPro;

public class CountUpTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timer;

    private float timeCount = 0f;

    void Update()
    {
        timeCount += Time.deltaTime;

        // 小数点2桁にフォーマットして表示
        timer.text = timeCount.ToString("F2");
    }
}
