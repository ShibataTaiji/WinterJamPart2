using DG.Tweening;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class GaugeMove : MonoBehaviour
{
    [SerializeField] private TimingGauge _gauge;
    [SerializeField] RectTransform gaugeRoot; // ゲージ全体の親
    [SerializeField] RectTransform target;

    private void Awake()
    {
        InGameManager.StartGame += Appear;
    }

    private void OnDestroy()
    {
        InGameManager.StartGame -= Appear;
    }

    void Appear()
    {
        gaugeRoot.DOKill();

        gaugeRoot.DOAnchorPosY(target.anchoredPosition.y, 0.6f)
            .SetEase(Ease.OutBack)
            .SetLink(gameObject)
            .OnComplete(Complete);
    }

    public void Disappear()
    {
        gaugeRoot.DOKill();

        gaugeRoot.DOAnchorPosY(-100, 0.5f)
            .SetEase(Ease.InBack)
            .SetLink(gameObject);
    }

    void Complete()
    {
        _gauge.StartGauge();
    }
}
