using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEditor;
using Debug = Carcassonne.Debug;

[Serializable]
public class Vertex
{
    public static GameObject dotPrefab;
    private static int idGen = 1000;

    public int tempId;
    public int ID { get; private set; }
    
    // Member function that returns an object of type IList.
    private IList<ValueDropdownItem<TileType>> ValuesFunction()
    {
        return new ValueDropdownList<TileType>
        {
            { TileType.field.ToString(), TileType.field },
            { TileType.city.ToString(), TileType.city },
            { TileType.road.ToString(), TileType.road },
            { TileType.monastery.ToString(), TileType.monastery }
        };
    }

    [ValueDropdown("ValuesFunction")]
    public TileType type;
    
    [HideInInspector]
    public Graph graph;
    [HideInInspector]
    public Tile _tile;
    
    public static Dictionary<TileType, Color> colors = new Dictionary<TileType, Color>();
    [HideInInspector] public GameObject _dot;
    [HideInInspector] public bool initialized;
    
    [Range(1, 5)]
    public int edgeCount;
    [HideInInspector]
    public HashSet<Vertex> edges = new HashSet<Vertex>();

    public virtual bool IsComplete()
    {
        return (edges.Count == edgeCount);
    }

    public static void Initialize()
    {
        dotPrefab = Resources.Load<GameObject>(@"Prefabs\Dot prefab");
        try
        {
            colors.Add(TileType.city, Color.yellow);
            colors.Add(TileType.road, Color.gray);
            colors.Add(TileType.field, Color.green);
            colors.Add(TileType.monastery, Color.red);
        }
        catch { }
    }

    public Vertex() { }

    public Vertex(Vertex other)
    {
        ID = idGen++;
        type = other.type;
        edgeCount = other.edgeCount;
    }
    
    public void AssignId(int id)
    {
        ID = id;
    }

    /*
    public int CompareTo(object obj)
    {
        if (obj == null) return 1;

        Vertex other = obj as Vertex;
        if (other != null)
            return this.ID.CompareTo(other.ID);
        else
            throw new ArgumentException("Object is not a Vertex");
    }*/
    
    public virtual void InitInstance(Tile tile, GameObject dot)
    {
        dot.transform.GetChild(0).GetComponent<SpriteRenderer>().color = colors[type];
        dot.GetComponent<Dot>().Initialize(ID);
        //dot.GetComponent<Dot>().Initialize(edgeCount);
        _dot = dot;
        _tile = tile;
        
        initialized = true;
    }

    public virtual void InitInstance(Tile tile)
    {
        _tile = tile;
        initialized = true;
    }

    public void DrawLines()
    {
        if(_dot == null) return;
        
        List<Vertex> list = edges.ToList();
        
        for(int i = 0; i < edgeCount && i < edges.Count; i++)
        {
            Vector3 delta = new Vector3(0, 0, 0);
            for (int j = 0; j < 10; j++)
            {
                delta += new Vector3(j / 1000f, j / 1000f, 0);
                Debug.DrawLine(_dot.transform.position + delta, list[i]._dot.transform.position + delta,
                    colors[type], 1000f);
            }
        }
    }
}
