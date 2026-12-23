using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Clicker : MonoBehaviour
{
    [SerializeField]
    private TimingGauge _gauge;
    [SerializeField]
    private GaugeMove _move;
    private bool isClick = false;

    private void Update()
    {
        if(Mouse.current.leftButton.isPressed && InGameManager.Instance.isClick)
        {
            isClick = true;
            _gauge.StopGauge();
            StartCoroutine(MoveClosing());
        }
    }

    IEnumerator MoveClosing()
    {
        yield return new WaitForSeconds(0.5f);
        _move.Disappear();
    }
}
