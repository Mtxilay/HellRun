using System;
using System.Collections;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static event Action TimeUpdated;

    private void Start()
    {
        StartCoroutine(TickEverySecond());
    }

    private IEnumerator TickEverySecond()
    {
        var wait = new WaitForSecondsRealtime(1f);
        while (true)
        {
            TimeUpdated?.Invoke();
            yield return wait;
        }
    }
}
