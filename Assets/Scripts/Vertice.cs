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

    public HashSet<Vertice> edges = new HashSet<Vertice>();

    public bool isComplete
    {
        get { return (edgeCount == edges.Count); }
    }

    public Vertice(TileType verticeType, int count = 1)
    {
        type = verticeType;
        //if(type == TileType.field) { edgeCount = 2;}
        edgeCount = count;
    }

    public Vertice(Vertice other)
    {
        type = other.type;
        edgeCount = other.edgeCount;
    }
}
