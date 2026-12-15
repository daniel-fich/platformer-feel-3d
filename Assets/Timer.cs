using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public bool IsStopped { get; private set; } = true;
    private Coroutine _timeoutAction;

    public void StartTimer(float seconds, Action timeoutAction = null)
    {
        StopTimer();
        IsStopped = false;
        _timeoutAction = StartCoroutine(AwaitTimeout(seconds, timeoutAction));
    }

    // Stops timer an cancels timeout action
    public void StopTimer()
    {
        IsStopped = true;
        if (_timeoutAction == null) return;

        StopCoroutine(_timeoutAction);
        _timeoutAction = null;
    }

    private IEnumerator AwaitTimeout(float seconds, Action timeoutAction = null)
    {
        yield return new WaitForSeconds(seconds);
        StopTimer();
        if (timeoutAction != null)
        {
            timeoutAction.Invoke();
        }
    }
}
