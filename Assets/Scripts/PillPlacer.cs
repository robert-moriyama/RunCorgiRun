using UnityEngine;

public class PillPlacer : TimedObjectPlacer
{
    void Start()
    {
        MinimumSecondsToWait = GameParameters.PillMinimumSecondsToWait;
        MaximumSecondsToWait = GameParameters.PillMaximumSecondsToWait;
    }
}
