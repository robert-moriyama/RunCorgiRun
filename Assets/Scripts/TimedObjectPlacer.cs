using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TimedObjectPlacer : MonoBehaviour
{
    public GameObject TimedObjectPrefab;
    
    public float MinimumSecondsToWait = 1f;
    public float MaximumSecondsToWait = 3f;
        
    private bool isOkToCreate = true;
    private bool isActive = false;
    private Coroutine countdownCoroutine;

    public void Update()
    {
        if (!isActive)
        {
            return;
        }
        
        if (isOkToCreate)
        {
            countdownCoroutine = StartCoroutine(CountdownUntilCreation());
        }
    }

    public void StartPlacing()
    {
        isActive = true;
        isOkToCreate = true;
    }

    public void StopPlacing()
    {
        isActive = false;
        isOkToCreate = false;

        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
        }

        CleanupPlacedObjects();
    }

    public void CleanupPlacedObjects()
    {
        // find all the objects we placed that are still on the board
        List<GameObject> placedObjects = GameObject.FindGameObjectsWithTag(TimedObjectPrefab.tag).ToList();
        
        // destroy them
        for (int i = 0; i < placedObjects.Count; i++)
        {
            Destroy(placedObjects[i]);
        }
    }

    IEnumerator CountdownUntilCreation()
    {
        isOkToCreate = false;
        float secondsToWait = Random.Range(MinimumSecondsToWait, MaximumSecondsToWait);
        yield return new WaitForSeconds(secondsToWait);
        Place();
        isOkToCreate = true;
    }
    
    public virtual void Place()
    {
        Instantiate(TimedObjectPrefab, SpawnTools.RandomLocationWorldSpace(), Quaternion.identity);
    }
}
