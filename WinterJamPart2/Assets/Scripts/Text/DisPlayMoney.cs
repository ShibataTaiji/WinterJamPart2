using TMPro;
using UnityEngine;

public class DisPlayMoney : MonoBehaviour
{
    private TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
        _text.text = PlayerData.Display();
    }
}
