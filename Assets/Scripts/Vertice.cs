using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vertice : MonoBehaviour
{
    public TileType type;
    public Graph graph;

    public Vertice(TileType verticeType)
    {
        type = verticeType;
    }
}
