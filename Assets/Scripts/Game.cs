using System;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameTimer GameTimer;
    public UI UI;
    public Corgi Corgi;
    public BeerPlacer BeerPlacer;
    public BonePlacer BonePlacer;
    public PillPlacer PillPlacer;
    public MoonshinePlacer MoonshinePlacer;
    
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

    public bool IsPlaying()
    {
        return isGameRunning;
    }

    public void OnStartButtonClicked()
    {
        UI.HideStartScreen();
        InitializeGame();
    }

    public void InitializeGame()
    {
        isGameRunning = true;
        GameTimer.StartTimer(GameParameters.GameDurationInSeconds, OnTimerFinished);
        StartPlacers();
        ScoreKeeper.ResetScore();
        UI.ResetScore();
        Corgi.Reset();
    }

    private void StartPlacers()
    {
        BeerPlacer.StartPlacing();
        BonePlacer.StartPlacing();
        PillPlacer.StartPlacing();
        MoonshinePlacer.StartPlacing();
    }

    private void StopPlacers()
    {
        BeerPlacer.StopPlacing();
        BonePlacer.StopPlacing();
        PillPlacer.StopPlacing();
        MoonshinePlacer.StopPlacing();
    }

    public void OnPlayAgainButtonClicked()
    {  
        UI.HideGameOverScreen();
        InitializeGame();
    }

    public void OnTimerFinished()
    {
        isGameRunning = false;
        UI.ShowGameOverScreen();
        StopPlacers();
    }
}
