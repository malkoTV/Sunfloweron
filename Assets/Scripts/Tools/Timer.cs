using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    public string Name { get; private set; }
    
    public bool isRunning { get; private set; }
    public Action TimerFinishedEvent;

    public double time { get; private set; }
    public double secondsLeft { get; private set; }

    public void Initialize(string processName, int timeSeconds, Action onFinished)
    {
        Name = processName;
        time = timeSeconds;
        secondsLeft = timeSeconds;
        TimerFinishedEvent = onFinished;
    }

    public void Begin()
    {
        isRunning = true;
    }

    public void Pause()
    {
        isRunning = false;
    }

    public void Stop()
    {
        isRunning = false;
        secondsLeft = time;
    }

    private void Update()
    {
        if (isRunning)
        {
            if (secondsLeft > 0)
            {
                secondsLeft -= Time.deltaTime;
            }
            else
            {
                secondsLeft = 0;
                isRunning = false;
                TimerFinishedEvent?.Invoke();
            }
        }
    }
}
