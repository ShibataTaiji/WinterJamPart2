using System.Collections.Generic;
using UnityEngine;

public class RequestManager : MonoBehaviour
{
    [SerializeField]
    private RequestDataBase _dataBase;
    [SerializeField]
    private RequestTexts[] _texts;
    private List<RequestData> data;

    private void Start()
    {
        data = _dataBase.Draw(_texts.Length);

        for(int i = 0; i < _texts.Length;i++)
        {
            _texts[i].RequestText.text = data[i].Request;
            _texts[i].RewardText.text = "報酬:"+ data[i].Reward.ToString() + "G";
            _texts[i].SetData(data[i]);
        }
    }

    public void OnReset()
    {
        PlayerData.OnReset();
    }
}
