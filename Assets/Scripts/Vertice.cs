using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Vertice : IComparable
{
    private static int idGen = 1000000;
    public int ID;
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

    public int CompareTo(object obj)
    {
        if (obj == null) return 1;

        Vertice other = obj as Vertice;
        if (other != null)
            return this.ID.CompareTo(other.ID);
        else
            throw new ArgumentException("Object is not a Vertice");
    }

    public Vertice(TileType verticeType, int count = 1)
    {
        type = verticeType;
        edgeCount = count;
        ID = idGen;
        idGen++;
    }

    public Vertice(Vertice other)
    {
        type = other.type;
        edgeCount = other.edgeCount;
        ID = idGen;
        idGen++;
    }
}
