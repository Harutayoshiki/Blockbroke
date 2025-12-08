using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public float minX = -7f;  // 左端
    public float maxX = 7f;   // 右端

    void Update()
    {
        float move = 0;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            move = 1f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            move = -1f;

        // 1. まず移動
        transform.Translate(move * speed * Time.deltaTime, 0, 0);

        // 2. 移動後に位置をクランプ（範囲に収める）
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }
}
