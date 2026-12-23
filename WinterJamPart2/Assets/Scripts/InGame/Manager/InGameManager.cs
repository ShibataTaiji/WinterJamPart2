using System;
using UnityEngine;

public class InGameManager : MonoBehaviour
{
    public InGameManager Instance { get; private set; }
    public static event Action StartGame;
    public static event Action FinishTalk;
    public bool isTalk = true;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartGame?.Invoke();
    }
}
