using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "RequestDataBase", menuName = "Scriptable Objects/RequestDataBase")]
public class RequestDataBase : ScriptableObject
{
    public List<RequestData> RequestsData;

    public List<RequestData> Draw(int count)
    {
        var pool = new List<RequestData>(RequestsData);
        count = Mathf.Clamp(count, 0, pool.Count);

        for (int i = 0; i < count; i++)
        {
            int r = Random.Range(i, pool.Count);
            (pool[i], pool[r]) = (pool[r], pool[i]);
        }

        return pool.GetRange(0, count);
    }
}

[Serializable]
public class RequestData
{
    [TextArea]
    public string Request;

    public int Reward;
    public Sprite BackGround;
    public TalkDataBase TalkDataBase;
    public TalkDataBase BigSuccess;
    public TalkDataBase Success;
    public TalkDataBase Miss;
}
