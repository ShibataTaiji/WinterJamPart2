using System;
using UnityEngine;

[CreateAssetMenu(fileName = "TalkDataBase", menuName = "Scriptable Objects/TalkDataBase")]
public class TalkDataBase : ScriptableObject
{
    public TalkData[] TalkDatas;
}

[Serializable]
public class TalkData
{

    public Sprite Client;

    [TextArea]
    public string Talk;
}
