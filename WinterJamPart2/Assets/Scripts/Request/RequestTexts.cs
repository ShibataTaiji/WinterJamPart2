using TMPro;
using UnityEngine;

public class RequestTexts : MonoBehaviour
{
    public TextMeshProUGUI RequestText => _requestText;
    public TextMeshProUGUI RewardText => _rewardText;
    public RequestData Data => _data;
    
    [SerializeField]
    private TextMeshProUGUI _requestText;
    [SerializeField]
    private TextMeshProUGUI _rewardText;
    private RequestData _data;

    public void SetData(RequestData data)
    {
        _data = data;
    }
}
