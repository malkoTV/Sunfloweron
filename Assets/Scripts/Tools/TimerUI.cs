using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    private static TimerUI instance;
    
    private Timer timer;
    private bool countdown;
    
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI numbersText;
    public TextMeshProUGUI unitsText;

    private void Awake()
    {
        instance = this;
        
        titleText.text = "";
        numbersText.text = "";
        unitsText.text = "";
        
        gameObject.SetActive(false);
    }

    private void FixedUpdate()
    {
        if (countdown)
        {
            numbersText.text = Math.Floor(timer.secondsLeft).ToString();
        }
    }

    private void ShowTimer(Timer timer)
    {
        this.timer = timer;
        titleText.text = timer.Name;
        //unitsText.text = "Seconds";
        
        countdown = true;
        FixedUpdate();
        
        gameObject.SetActive(true);
    }

    private void HideTimer()
    {
        gameObject.SetActive(false);
        timer = null;
        countdown = false;
    }

    public static void ShowTimer_Static(Timer timer)
    {
        instance.ShowTimer(timer);
    }

    public static void HideTimer_Static()
    {
        if (instance != null)
        {
            instance.HideTimer();
        }
    }
}
