using DG.Tweening;
using UnityEngine;

public class Fade : MonoBehaviour
{
    private CanvasGroup _group;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _group.blocksRaycasts = true;
        _group.DOFade(0, 1f)
            .OnComplete(() => _group.blocksRaycasts = false);
    }
}
