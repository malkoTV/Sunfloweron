using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vertice : MonoBehaviour
{
    public TileType type;
    public Graph graph;

    public int edgeCount
    {
        private set;
        get;
    }
    Vertice[] edges;

    public Vertice(TileType verticeType, int count = 1)
    {
        type = verticeType;
        //if(type == TileType.field) { edgeCount = 2;}
        edgeCount = count;
        edges = new Vertice[edgeCount];
    }
}
