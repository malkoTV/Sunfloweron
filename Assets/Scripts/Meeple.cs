using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Debug = Carcassonne.Debug;

public class Meeple : MonoBehaviour
{
    public bool Placed { get; private set; }
    public Side side;
    public Player player { get; set; }
    public Graph graph;
    public Vertex vertex;
    protected Tile _tile;

    private SpriteRenderer sr;
    private BoxCollider2D collider;
    private ObjectDrag _objectDrag;
    public GameObject outline;
    
    private static Dictionary<Side, Vector2> positions = new Dictionary<Side, Vector2>();
    private static double difference = 0.05;
    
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
    
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        collider = GetComponent<BoxCollider2D>();
        _objectDrag = GetComponent<ObjectDrag>();
        _objectDrag.Initialize(GameManager.current.board.gridSize / 2f, OnMoved);
    }

    public void InitInstance(Player player, Tile tile)
    {
        this.player = player;
        sr.color = player.Color;

        _tile = tile;
    }

    public void OnMoved()
    {
        vertex = DetectVertex();

        if (vertex != null)
        {
            GameManager.current.board.UpdateVertexText(vertex.type.ToString());
        }
        else
        {
            GameManager.current.board.UpdateVertexText("");
        }
    }
    
    public bool CheckPlacement()
    {
        //get the vertex
        vertex = DetectVertex();

        if (vertex == null)
        {
            Debug.Log("Placement point is not valid");
            return false;
        }
        
        //check if the graph on it is not taken
        if (vertex.graph.IsTaken)
        {
            Debug.Log("This territory is already taken");
            return false;
        }
        
        return true;
    }

    private Vertex DetectVertex()
    {
        Vector3 localPos = transform.position - _tile.transform.position;

        bool vertexDetected = false;
        
        //get the position on the tile
        foreach (var pair in positions)
        {
            Vector3 direction = (Vector3)pair.Value - localPos;
            
            if (direction.sqrMagnitude <= difference)
            {
                side = pair.Key;
                vertexDetected = true;
                break;
            }
        }

        if (!vertexDetected)
        {
            return null;
        }

        if (!_tile.vertices.ContainsKey(side))
        {
            return null;
        }
        
        return _tile.vertices[side];
    }
    
    private List<Collider2D> GetSurroundings()
    {
        ContactFilter2D contactFilter = new ContactFilter2D();
        List<Collider2D> surroundings = new List<Collider2D>(4);
        collider.OverlapCollider(contactFilter, surroundings);

        return surroundings;
    }

    public void Place()
    {
        player.TakeMeeple();
        graph = vertex.graph;
        graph.meeples.Add(this);
        
        Destroy(_objectDrag);
        
        Placed = true;
    }
    
    public void Deselect()
    {
        if (outline != null)
        {
            Destroy(outline);
        }
    }

    public void ReturnMeeple()
    {
        player.ReturnMeeple();
        Destroy(gameObject);
    }
}
