using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Tile", menuName = "Board/Tile", order = 1)]
public class Tile : ScriptableObject
{
    public int index;
    public Sprite sprite;
    public bool shield;
    public bool cloister;
}

public enum Side
{
    center,
    top,
    bottom,
    left,
    right,
    top_left,
    top_right,
    bottom_left,
    bottom_right
}

public enum TileType
{
    city,
    road,
    field,
    cloister
}
