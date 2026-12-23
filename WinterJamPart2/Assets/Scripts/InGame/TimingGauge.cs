using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class TimingGauge : MonoBehaviour
{
    [SerializeField] RectTransform bar;
    [SerializeField] RectTransform greenZone;
    [SerializeField] RectTransform pointer;
    [SerializeField] RectTransform target;
    [SerializeField] float duration = 1f; // 片道の秒数
    [SerializeField] UnityEvent<bool> onStopped;

    Tween tween;

    void Start() => StartGauge();

    public void StartGauge()
    {
        tween?.Kill();

        tween = pointer.DOAnchorPosX(target.anchoredPosition.x, duration)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }

    public void StopGauge() // ボタンから呼ぶ
    {
        if (tween == null || !tween.IsActive()) return;
        tween.Kill();

        float distance = Mathf.Abs(
            pointer.anchoredPosition.x
            - greenZone.anchoredPosition.x);
        onStopped.Invoke(distance <= greenZone.rect.width / 2f);
    }
}
