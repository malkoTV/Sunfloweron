using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graph : MonoBehaviour
{
    private List<Vertice> vertices = new List<Vertice>();
    TileType type;
    bool complete;

    public Graph(Vertice first)
    {
        vertices.Add(first);
        type = first.type;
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
        if(!vertices.Contains(toAdd))
        {
            vertices.Add(toAdd);
        }
    }
}
