using System;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

[CreateAssetMenu(fileName = "TalkDataBase", menuName = "Scriptable Objects/TalkDataBase")]
public class TalkDataBase : ScriptableObject
{
    public TalkData[] TalkDatas;
    
    public void SetData(Image image,TextMeshProUGUI text,int index)
    {
        text.text = TalkDatas[index].Talk;
        image.sprite = TalkDatas[index].Client;
    }
}

[Serializable]
public class TalkData
{

    public Sprite Client;

    [TextArea]
    public string Talk;
}
