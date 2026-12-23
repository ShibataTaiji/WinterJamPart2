using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Image = UnityEngine.UI.Image;

public class TalkManager : MonoBehaviour
{
    [SerializeField]
    private Image _charactor;
    [SerializeField]
    private TextMeshProUGUI _talkText;
    private int counter = 0;
    private RequestData _data;
    private bool isClick = false;
    private bool isGamePlaying = false; 
    private TalkDataBase data;

    public void Next(InputAction.CallbackContext context)
    {
        if (!isClick) return;
        if (!context.performed) return;
        if (_data == null) return;

        if (counter + 1 >= _data.TalkDataBase.TalkDatas.Length)
        {
            isClick = false;

            if (!isGamePlaying)
            {
                isGamePlaying = true;
                InGameManager.Instance.StartGame();
            }
            else SceneManager.LoadScene("Title");

            _talkText.text = "";
            return;
        }

        counter++;
        OnSet(counter);
        isClick = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _data = SavaRequestData.GetRequestData();
        data = _data.TalkDataBase;
        OnSet(counter);
    }

    public void OnChangeType(TalkDataBase type)
    {
        data = type;
        counter = 0;
        OnSet(counter);
    }

    void OnSet(int index)
    {
        data.SetData(_charactor, _talkText, index);
        StartCoroutine(WaitTime());
    }

    IEnumerator WaitTime()
    {
        yield return new WaitForSeconds(0.3f);
        isClick = true;
    }
}
