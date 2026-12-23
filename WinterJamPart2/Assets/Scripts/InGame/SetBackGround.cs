using UnityEngine;

public class SetBackGround : MonoBehaviour
{
    private SpriteRenderer _rendere;

    private void Awake()
    {
        _rendere = GetComponent<SpriteRenderer>();

        if (SavaRequestData.HavingData == null)
        {
            return;
        }

        _rendere.sprite = SavaRequestData.HavingData.BackGround;
    }
}
