using UnityEngine;

public class tiime : MonoBehaviour
{
   private int time;
   [seliarizeField]private Text timer;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time = 0;
        time += time.deltaTime;
        timer.text = $"{time.tostring("D3")}";
    }
}
