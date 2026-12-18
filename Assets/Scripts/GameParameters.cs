using UnityEngine;

public static class GameParameters
{
    public static int GameDurationInSeconds = 60;
    
    public static float CorgiMoveSpeed = 7f;
    public static float CorgiDrunkSeconds = 6f;

    public static float PoopSecondsOnScreen = 5f;
    
    public static float BeerSecondsOnScreen = 7f;
    public static float BeerMinimumSecondsToWait = 1f;
    public static float BeerMaximumSecondsToWait = 3f;
    public static float BeerPulseAmount = 0.4f;
    public static float BeerPulseSpeed = 5f;

    public static float BoneSecondsOnScreen = 2f;
    public static float BoneMinimumSecondsToWait = 2f;
    public static float BoneMaximumSecondsToWait = 5f;
    public static float BoneWaggleAngle = 45f;
    public static float BoneWaggleSpeed = 1f;
    
    public static float PillSecondsOnScreen = 3f;
    public static float PillMinimumSecondsToWait = 3f;
    public static float PillMaximumSecondsToWait = 6f;
    public static float PillSpinDegreesPerSecond = 360f;

    public static float MoonshineSecondsOnScreen = 5f;
    public static float MoonshineMinimumSecondsToWait = 0.5f;
    public static float MoonshineMaximumSecondsToWait = 2f;

    public static int RandomMoveCounterMinimumFramesToWait = 60;
    public static int RandomMoveCounterMaximumFramesToWait = 240;
}
