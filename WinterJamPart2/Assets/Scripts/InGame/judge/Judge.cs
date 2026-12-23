using UnityEngine;

public class Judge : MonoBehaviour
{
    public void OnResult(GaugeResult result)
    {
        switch (result)
        {
            case GaugeResult.Green: 
                Debug.Log("大成功");
                break;
            case GaugeResult.Orange:
                Debug.Log("成功");
                break;
            case GaugeResult.Miss:
                Debug.Log("失敗"); 
                break;
        }
    }
}
