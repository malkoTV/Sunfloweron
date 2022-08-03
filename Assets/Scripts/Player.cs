using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class Player
{
    public Color Color;
    public string Name;

    [SerializeField] 
    public int Score { get; private set; }

    [SerializeField, ReadOnly] 
    public int MeepleCount { get; private set; }
    
    public bool HasMeeples { get { return (MeepleCount > 0); }}

    public PlayerUI playerUI;

    public Player(string name, Color color, PlayerUI plUI)
    {
        MeepleCount = 8;
        Name = name;
        Color = color;

        playerUI = plUI;
        playerUI.Initialize(this);
    }

    public void TakeMeeple()
    {
        if (MeepleCount > 0)
        {
            MeepleCount--;
            playerUI.UpdateUI();
        }
    }

    public void ReturnMeeple()
    {
        MeepleCount++;
        playerUI.UpdateUI();
    }

    public void AddPoints(int score)
    {
        Score += score;
        playerUI.UpdateUI();
    }
}
