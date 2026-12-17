using System;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameTimer GameTimer;
    public UI UI;
    
    private bool isGameRunning = false;

    public void Start()
    {
        UI.HideGameOverScreen();
        UI.ShowStartScreen();
    }
    
    public void Update()
    {
        if (isGameRunning)
        {
            UI.ShowTime();
        }
    }

    public void OnStartButtonClicked()
    {
        isGameRunning = true;
        GameTimer.StartTimer(GameParameters.GameDurationInSeconds, OnTimerFinished);
        UI.HideStartScreen();
    }

    public void OnPlayAgainButtonClicked()
    {
        
    }

    public void OnTimerFinished()
    {
        isGameRunning = false;
        UI.ShowGameOverScreen();
    }
}
