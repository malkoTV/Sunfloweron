using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class Vertice : IComparable
{
    public static GameObject dotPrefab;
    private static int idGen = 1000000;
    public int ID;
    public TileType type;
    public Graph graph;
    private TileScript tileScript;
    private GameObject dot;
    public bool initialized = false;
    private static Dictionary<TileType, Color> colors = new Dictionary<TileType, Color>();

    public static void Initialize()
    {
        dotPrefab = Resources.Load<GameObject>(@"Prefabs\Dot prefab");
        colors.Add(TileType.city, Color.yellow);
        colors.Add(TileType.cloister, Color.red);
        colors.Add(TileType.road, Color.gray);
        colors.Add(TileType.field, Color.green);
    }
    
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

    private LineRenderer lineRenderer;
    
    public void InitInstance(TileScript tileSc, GameObject dot)
    {
        dot.GetComponent<SpriteRenderer>().color = colors[type];
        this.dot = dot;
        initialized = true;
        tileScript = tileSc;
        
        
        lineRenderer = tileSc.gameObject.AddComponent<LineRenderer>();
        
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;

        lineRenderer.startColor = colors[type];
        lineRenderer.endColor = colors[type];
    }

    public void DrawLines()
    {
        lineRenderer.SetVertexCount(edges.Count);
        Board.LineRenderer.SetPosition(0, dot.transform.position + Vector3.back);
        List<Vertice> list = edges.ToList();
        
        for(int i = 0; i < edgeCount; i++)
        {
            lineRenderer.SetPosition(i + 1, list[i].dot.transform.position);
        }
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
