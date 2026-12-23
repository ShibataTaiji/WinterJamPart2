using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class RequesttButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler, IPointerDownHandler
{
    private RequestTexts _texts;

    void Awake()
    {
        _texts = GetComponent<RequestTexts>();
    }

    public void OnPointerEnter(PointerEventData data)
    {
        transform.DOScale(Vector3.one * 1.2f, 0.3f);
    }

    public void OnPointerExit(PointerEventData data)
    {
        transform.DOScale(Vector3.one, 0.3f);
    }

    public void OnPointerDown(PointerEventData data)
    {
        SavaRequestData.SetHavingData(_texts.Data);
        SceneManager.LoadScene("InGame");
    }
}
