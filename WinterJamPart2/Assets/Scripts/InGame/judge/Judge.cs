using UnityEditor.Overlays;
using UnityEngine;

public class Judge : MonoBehaviour
{
    [SerializeField]
    private TalkManager manager;

    public void OnResult(GaugeResult result)
    {
        switch (result)
        {
            case GaugeResult.Green:
                manager.OnChangeType(SavaRequestData.HavingData.BigSuccess);
                PlayerData.AddMoney(SavaRequestData.HavingData.Reward * 2);
                break;
            case GaugeResult.Orange:
                manager.OnChangeType(SavaRequestData.HavingData.Success);
                PlayerData.AddMoney(SavaRequestData.HavingData.Reward);
                break;
            case GaugeResult.Miss:
                manager.OnChangeType(SavaRequestData.HavingData.Miss);
                PlayerData.Compensation(SavaRequestData.HavingData.Reward);
                break;
        }
    }
}
