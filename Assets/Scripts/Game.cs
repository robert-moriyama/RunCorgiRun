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
    public Music Music;
    public Sounds Sounds;
    
    private bool isGameRunning = false;

    public void Start()
    {
        UI.HideGameOverScreen();
        UI.ShowStartScreen();
        Music.PlayMenuMusic();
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
        Sounds.PlayPoopSound();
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
        Music.PlayGameMusic();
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
        Music.PlayMenuMusic();
    }
}
