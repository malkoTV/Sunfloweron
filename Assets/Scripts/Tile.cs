using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEditor;
using Debug = Carcassonne.Debug;

public class Tile : SerializedMonoBehaviour
{
    public int Index { get; private set; }
    
    double difference = 0.05;

    public bool shield;
    
    public bool Placed { get; private set; }

    [HideInInspector]
    public Dictionary<Side, Tile> neighbours = new Dictionary<Side, Tile>();

    public BoxCollider2D tileCollider;
    public static Vector3 colliderSize;

    private ObjectDrag _objectDrag;
    public GameObject outline;

    //vertices present on the tiles
    //public Dictionary<Side, Vertex> vertices = new Dictionary<Side, Vertex>();
    private static Dictionary<Side, Vector2> positions = new Dictionary<Side, Vector2>();

    public SerializableDictionary<Side, Vertex> vertices = new SerializableDictionary<Side, Vertex>();

    public static void Initialize()
    {
        float magnitude = GameManager.current.board.gridSize.x / 2f;
        
        positions.Clear();
        
        positions.Add(Side.top, Vector2.up * magnitude);
        positions.Add(Side.bottom, Vector2.down * magnitude);
        positions.Add(Side.right, Vector2.right * magnitude);
        positions.Add(Side.left, Vector2.left * magnitude);
        
        positions.Add(Side.top_left, (Vector2.up + Vector2.left) * magnitude);
        positions.Add(Side.top_right, (Vector2.up + Vector2.right) * magnitude);
        positions.Add(Side.bottom_left, (Vector2.down + Vector2.left) * magnitude);
        positions.Add(Side.bottom_right, (Vector2.down + Vector2.right) * magnitude);
        
        positions.Add(Side.center, Vector2.zero);
    }

    [OnInspectorGUI]
    private void OnGUI()
    {
        foreach (var side in Sides())
        {
            if (!vertices.ContainsKey(side) && side != Side.center)
            {
                vertices.Add(side, new Vertex());
            }
        }
    }
    
    void Awake()
    {
        
        tileCollider = GetComponent<BoxCollider2D>();
        colliderSize = tileCollider.size;

        _objectDrag = GetComponent<ObjectDrag>();
        if (_objectDrag != null)
        {
            _objectDrag.Initialize(GameManager.current.board.gridSize);
        }

        //outline.GetComponent<SpriteRenderer>().sortingOrder = 3;
    }

    void Start()
    {
        //Visualize();
    }

    public void InitInstance(int i)
    {
        Index = i;
        
        GenerateIds();
        
        foreach (var key in vertices.Keys)
        {
            if (!vertices[key].initialized)
            {
                vertices[key].InitInstance(this);
            }
        }
    }
    
    private void GenerateIds()
    {
        Dictionary<int, Vertex> unique = new Dictionary<int, Vertex>();
        Dictionary<Vertex, List<Side>> reversed = new Dictionary<Vertex, List<Side>>();

        foreach (var side in vertices.Keys.ToList())
        {
            int id = vertices[side].tempId;
            
            if (unique.Keys.Contains(id))
            {
                reversed[unique[id]].Add(side);
            }
            else
            {
                unique.Add(id, vertices[side]);
                
                reversed.Add(vertices[side], new List<Side>());
                reversed[vertices[side]].Add(side);
            }
        }
        
        vertices.Clear();

        foreach (var key in reversed.Keys)
        {
            Vertex vertex = new Vertex(key);
            for (int i = 0; i < reversed[key].Count; i++)
            {
                vertices.Add(reversed[key][i], vertex);
            }
        }

        if (vertices.ContainsKey(Side.center))
        {
            if (vertices[Side.center].type == TileType.monastery)
            {
                vertices[Side.center] = new Monastery();
            }
        }
    }

    private void Visualize()
    {
        foreach (var key in vertices.Keys)
        {
            if (!vertices[key].initialized)
            {
                /*
                //IF UNITY EDITOR
                var temp = Instantiate(Vertex.dotPrefab, positions[key], 
                    Quaternion.identity, transform);
                vertices[key].InitInstance(this, temp);
                */
                vertices[key].InitInstance(this);
            }
        }
    }

    public bool CheckPlacement()
    {
        FindNext();
        
        if(neighbours.Keys.Count == 0)
        {
            Debug.Log("No neighbours");
            return false;
        }
        
        if (neighbours.ContainsKey(Side.center))
        {
            Debug.Log("Overlapping another tile");
            return false;
        }
        
        foreach(Side side in neighbours.Keys)
        {
            if(vertices[side].type != neighbours[side].vertices[Opposite(side)].type)
            {
                Debug.Log("Sides types do not match!");
                return false;
            }
        }

        return true;
    }

    public void Print()
    {
        foreach(Side s in vertices.Keys)
        {
            Debug.Log(String.Format("side: {0} type: {1} ID: {2}", s, vertices[s].type, vertices[s].ID));
        }
    }

    public List<Collider2D> GetSurroundings()
    {
        tileCollider.size = new Vector3(4, 4, 0);

        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(LayerMask.GetMask("Tiles"));
        contactFilter.useLayerMask = true;
        List<Collider2D> surroundings = new List<Collider2D>(9);
        tileCollider.OverlapCollider(contactFilter, surroundings);

        tileCollider.size = colliderSize;

        return surroundings;
    }
    
    private void FindNext()
    {
        neighbours.Clear();

        var surroundings = GetSurroundings();

        for (int j = 0; j < surroundings.Count; j++)
        {
            GameObject tempObj = surroundings[j].gameObject;
            
            if (!tempObj.CompareTag("Tile"))
            {
                continue;
            }
                
            Vector3 direction = tempObj.transform.position - gameObject.transform.position;

            if (Math.Abs(direction.sqrMagnitude - new Vector3(colliderSize.x, 0, 0).sqrMagnitude) <= difference)
            {
                direction = direction.normalized;

                if (Math.Abs(direction.y - 1.0) <= difference)
                {
                    neighbours.Add(Side.top, tempObj.GetComponent<Tile>());
                }
                else if (Math.Abs(direction.x - 1.0) <= difference)
                {
                    neighbours.Add(Side.right, tempObj.GetComponent<Tile>());
                }
                else if (Math.Abs(direction.y - (-1.0)) <= difference)
                {
                    neighbours.Add(Side.bottom, tempObj.GetComponent<Tile>());
                }
                else if (Math.Abs(direction.x - (-1.0)) <= difference)
                {
                    neighbours.Add(Side.left, tempObj.GetComponent<Tile>());
                }
            }
           
            if(Math.Abs(direction.x) <= difference && 
               Math.Abs(direction.y) <= difference)
            {
                if (!neighbours.ContainsKey(Side.center))
                {
                    neighbours.Add(Side.center, tempObj.GetComponent<Tile>());
                }
            }
        }
    }

    #region Sides Utils
    
    private static Side Opposite(Side side)
    {
        switch (side)
        {
            case Side.top: return Side.bottom;
            case Side.right: return Side.left;
            case Side.bottom: return Side.top;
            case Side.left: return Side.right;
            default: return Side.top;
                //throw an exception
        }
    }

    public static Side[] OppositeSubSidesInDir(Side side)
    {
        switch (side)
        {
            case Side.top: return new []{Side.bottom_left, Side.bottom_right};
            case Side.bottom: return new []{Side.top_left, Side.top_right};
            case Side.left: return new[]{Side.top_right, Side.bottom_right};
            case Side.right: return new []{Side.top_left, Side.bottom_left};
            default: return null;
            //throw an exception
        }
    }

    private static Side SubSideInDir(Side mainSub, Side subSide)
    {
        switch (mainSub)
        {
            case Side.top:
                switch (subSide)
                {
                    case Side.bottom_left:
                        return Side.top_left;
                    case Side.bottom_right:
                        return Side.top_right;
                }
                break;
            case Side.bottom:
                switch (subSide)
                {
                    case Side.top_left:
                        return Side.bottom_left;
                    case Side.top_right:
                        return Side.bottom_right;
                }
                break;
            case Side.left:
                switch (subSide)
                {
                    case Side.top_right:
                        return Side.top_left;
                    case Side.bottom_right:
                        return Side.bottom_left;
                }
                break;
            case Side.right:
                switch (subSide)
                {
                    case Side.top_left:
                        return Side.top_right;
                    case Side.bottom_left:
                        return Side.bottom_right;
                }
                break;
            //throw an exception
        }

        return Side.top;
    }

    public static Side[] Sides()
    {
        Side[] arr = { Side.top, Side.right, Side.bottom, Side.left,
        Side.top_right, Side.bottom_right, Side.top_left, Side.bottom_left };
        return arr;
    }

    public static Side[] MainSides()
    {
        Side[] arr = { Side.top, Side.right, Side.bottom, Side.left };
        return arr;
    }

    public static Side[] SubSides()
    {
        Side[] arr = { Side.top_right, Side.bottom_right, Side.top_left, Side.bottom_left };
        return arr;
    }

    public static Side[] NextSides(Side side)
    {
        switch (side)
        {
            case Side.top: return new []{Side.top_left, Side.top_right};
            case Side.bottom: return new []{Side.bottom_left, Side.bottom_right};
            case Side.left: return new []{Side.top_left, Side.bottom_left};
            case Side.right: return new[]{Side.top_right, Side.bottom_right};
            
            case Side.top_left: return new []{Side.top, Side.left};
            case Side.top_right: return new []{Side.top, Side.right};
            case Side.bottom_left: return new []{Side.bottom, Side.left};
            case Side.bottom_right: return new[]{Side.bottom, Side.right};
            
            default: return null;
            //throw an exception
        }
    }

    #endregion
    
    public void Rotate()
    {
        //COUNTERCLOCKWISE
        /*
        SerializableDictionary<Side, Vertex> temp = new SerializableDictionary<Side, Vertex>();

        temp.Add(Side.top, vertices[Side.right]);
        temp.Add(Side.right, vertices[Side.bottom]);
        temp.Add(Side.bottom, vertices[Side.left]);
        temp.Add(Side.left, vertices[Side.top]);

        temp.Add(Side.top_left, vertices[Side.top_right]);
        temp.Add(Side.top_right, vertices[Side.bottom_right]);
        temp.Add(Side.bottom_right, vertices[Side.bottom_left]);
        temp.Add(Side.bottom_left, vertices[Side.top_left]);
        
        temp.Add(Side.center, vertices[Side.center]);

        vertices = temp;

        transform.Rotate(Vector3.forward * 90);*/
        
        //CLOCKWISE
        SerializableDictionary<Side, Vertex> temp = new SerializableDictionary<Side, Vertex>();

        temp.Add(Side.top, vertices[Side.left]);
        temp.Add(Side.right, vertices[Side.top]);
        temp.Add(Side.bottom, vertices[Side.right]);
        temp.Add(Side.left, vertices[Side.bottom]);

        temp.Add(Side.top_left, vertices[Side.bottom_left]);
        temp.Add(Side.top_right, vertices[Side.top_left]);
        temp.Add(Side.bottom_right, vertices[Side.top_right]);
        temp.Add(Side.bottom_left, vertices[Side.bottom_right]);

        if (vertices.ContainsKey(Side.center))
        {
            temp.Add(Side.center, vertices[Side.center]);
        }

        vertices = temp;

        transform.Rotate(Vector3.back * 90);
    }

    public void Place()
    {
        foreach (Side side in neighbours.Keys)
        {
            //connect each neighbour to the current tile 
            if (neighbours[side].neighbours.ContainsKey(Opposite(side)))
            {
                neighbours[side].neighbours.Add(Opposite(side), this);
            }
            else
            {
                neighbours[side].neighbours[Opposite(side)] = this;
            }

            ConnectVertices(vertices[side], neighbours[side].vertices[Opposite(side)]);
        }

        foreach (var side in neighbours.Keys)
        {
            if (vertices[side].type == TileType.road)
            {
                foreach (var opposite in OppositeSubSidesInDir(side))
                {
                    var adjacent = SubSideInDir(side, opposite);
                    
                    ConnectVertices(vertices[adjacent], neighbours[side].vertices[opposite]);
                }
            }
        }

        foreach(Side side in Sides())
        {
            if (vertices[side].graph == null)
            {
                //vertice is "hanging" and needs a graph
                vertices[side].graph = new Graph(vertices[side]);
                GameManager.current.board.graphs.Add(vertices[side].graph);
            }
        }

        foreach (var ver in vertices.Values)
        {
            /*
              ver.DrawLines();
              ver._dot.GetComponent<Dot>().Initialize(ver.ID);*/
        }
        
        Destroy(_objectDrag);
        
        Placed = true;
    }

    public void Deselect()
    {
        try
        {
            Destroy(outline);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    private void ConnectVertices(Vertex v1, Vertex v2)
    {
        v1.edges.Add(v2); //this tile to neighbour
        v2.edges.Add(v1); //neighbour to this

        //connect this (new) tile to existing graphs
        //if a vertex already has a graph - skip
        if (v1.graph == null)
        {
            v1.graph = v2.graph;
            v1.graph.AddVertice(v1);
        }
        else
        {
            if (v1.graph.CompareTo(v2.graph) != 0)
            {
                //have to merge graphs 
                v2.graph.Merge(v1.graph);
            }
        }
    }
}

public enum Side
{
    top,
    bottom,
    left,
    right,
    top_left,
    top_right,
    bottom_left,
    bottom_right,
    center
}

public enum TileType
{
    city,
    road,
    field,
    monastery
}