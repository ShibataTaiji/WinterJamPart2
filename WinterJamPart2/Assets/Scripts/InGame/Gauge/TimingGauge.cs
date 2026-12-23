using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class TimingGauge : MonoBehaviour
{
    [SerializeField] RectTransform bar;
    [SerializeField] RectTransform greenZone;
    [SerializeField] RectTransform pointer;
    [SerializeField] RectTransform target;
    [SerializeField] RectTransform[] orangeZone;
    [SerializeField] float duration = 1f; // 片道の秒数
    [SerializeField] UnityEvent<GaugeResult> onStopped;
    Tween tween;

    public void ChangeDuration(int value)
    {
        duration = value;
    }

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

        float x = pointer.anchoredPosition.x;
        float distance = Mathf.Abs(
            pointer.anchoredPosition.x
            - greenZone.anchoredPosition.x);

        GaugeResult result = GaugeResult.Miss;

        if (distance <= greenZone.rect.width / 2f)
        {
            result = GaugeResult.Green;
        }
        else
        {
            foreach (var orange in orangeZone)
            {
                distance = Mathf.Abs(x - orange.anchoredPosition.x);

                if (distance <= orange.rect.width / 2f)
                {
                    result = GaugeResult.Orange;
                }
            }
        }

        onStopped.Invoke(result);
    }
}

public enum GaugeResult
{
    Green,
    Orange,
    Miss
}