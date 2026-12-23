using System;
using UnityEngine;

public class InGameManager : MonoBehaviour
{
    public static InGameManager Instance { get; private set; }
    public static event Action OnStartGame;
    public static event Action FinishTalk;
    public bool isClick = false;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartGame()
    {
        OnStartGame?.Invoke();
    }
}
