using UnityEngine;

public class SetBackGround : MonoBehaviour
{
    private SpriteRenderer _rendere;

    private void Awake()
    {
        _rendere = GetComponent<SpriteRenderer>();

        _rendere.sprite = SavaRequestData.HavingData.BackGround;
    }
}
