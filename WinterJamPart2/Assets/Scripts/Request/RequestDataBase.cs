using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RequestDataBase", menuName = "Scriptable Objects/RequestDataBase")]
public class RequestDataBase : ScriptableObject
{
    public List<RequestData> RequestsData;
}

[Serializable]
public class RequestData
{
    [TextArea]
    public string Request;

    public int Reward;
}
