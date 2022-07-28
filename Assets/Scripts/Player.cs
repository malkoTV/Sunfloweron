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
    private int MeepleCount = 8;
    
    public bool HasMeeples { get { return (MeepleCount > 0); }}

    public Player(string name, Color color)
    {
        Name = name;
        Color = color;
    }

    public void TakeMeeple()
    {
        MeepleCount--;
    }

    public void ReturnMeeple()
    {
        MeepleCount++;
    }

    public void AddPoints(int score)
    {
        Score += score;
    }
}
