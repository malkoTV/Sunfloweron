using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Graph : IComparable
{
    private static int idGen = 2000000;
    public int ID;
    public static Board board;
    private List<Vertice> vertices = new List<Vertice>();
    public TileType type;
    bool complete;

    public Graph(Vertice first)
    {
        vertices.Add(first);
        type = first.type;
        ID = idGen;
        idGen++;
    }

    public int CompareTo(object obj)
    {
        if (obj == null) return 1;

        Graph other = obj as Graph;
        if (other != null)
            return this.ID.CompareTo(other.ID);
        else
            throw new ArgumentException("Object is not a Graph");
    }

    public bool isComplete()
    {
        foreach (Vertice vert in vertices)
        {
            if (!vert.isComplete)
            {
                complete = false;
                break;
            }
        }
        return complete;
    }

    public void AddVertice(Vertice toAdd)
    {
        if(!vertices.Contains(toAdd) && toAdd.type == type)
        {
            vertices.Add(toAdd);
        }
    }

    public void Merge(Graph other)
    {
        for(int i = 0; i < vertices.Count; i++)
        {
            vertices[i].graph = other;
        }

        other.vertices.AddRange(this.vertices);
        board.graphs.Remove(this);
    }
}
