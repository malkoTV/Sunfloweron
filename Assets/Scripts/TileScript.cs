using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;

public class TileScript : MonoBehaviour
{
    public static Board board;
    double difference = 0.05;

    //scriptable object
    public Tile tile;

    public int index;
    public bool NotPlaced
    {
        get;
        private set;
    }

    public Dictionary<Side, TileScript> neighbours = new Dictionary<Side, TileScript>();

    BoxCollider2D tileCollider;
    public static Vector3 colliderSize;
    SpriteRenderer sr;

    //vertices present on the tiles
    public Dictionary<Side, Vertice> vertices = new Dictionary<Side, Vertice>();
    List<Vertice> vl = new List<Vertice>();

    private static Dictionary<Side, Vector2> positions = new Dictionary<Side, Vector2>();

    public static void Init()
    {
        float magnitude = 0.6f;
        
        positions.Add(Side.top, Vector2.up * magnitude);
        positions.Add(Side.bottom, Vector2.down * magnitude);
        positions.Add(Side.right, Vector2.right * magnitude);
        positions.Add(Side.left, Vector2.left * magnitude);
        
        positions.Add(Side.top_left, (Vector2.up + Vector2.left) * magnitude);
        positions.Add(Side.top_right, (Vector2.up + Vector2.right) * magnitude);
        positions.Add(Side.bottom_left, (Vector2.down + Vector2.left) * magnitude);
        positions.Add(Side.bottom_right, (Vector2.down + Vector2.right) * magnitude);
        
        /*foreach (var key in positions.Keys)
        {
            Debug.Log(key + " " + positions[key]);
        }*/
    }
    
    void Awake()
    {
        tileCollider = GetComponent<BoxCollider2D>();
        colliderSize = tileCollider.size;
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        NotPlaced = true;
    }

    public void Initialize(int idx)
    {
        tile = CardDeck.tileScrObj[idx];
        NotPlaced = true;

        Dictionary<Side, Vertice> vertices = CardDeck.dicts[idx];
        vl = vertices.Values.ToList().GroupBy(el => el.ID).Select(gr => gr.First()).ToList();
        List<Vertice> verList = new List<Vertice>();

        foreach (Vertice v in vl)
        {
            verList.Add(new Vertice(v));
        }
        //Debug.Log(String.Format("Side count {0}", vertices.Keys.Count));
        foreach (Side s in vertices.Keys)
        {
            int index = vl.IndexOf(vertices[s]);
            this.vertices.Add(s, verList.ElementAt(index));
            //Debug.Log(String.Format("Side {0} type {1}", s, this.vertices[s].ID));
        }
        
        Visualize();
    }

    private void Visualize()
    {
        foreach (var key in vertices.Keys)
        {
            if (!vertices[key].initialized)
            {
                var temp = Instantiate(Vertice.dotPrefab, 
                    positions[key], Quaternion.identity, transform);
                vertices[key].InitInstance(this, temp);
            }
        }
    }

    public bool CheckPlacement()
    {
        FindNext(this, tileCollider);
        if(neighbours.Keys.Count == 0)
        {
            Debug.Log("No neighbours");
            return false;
        }

        foreach(Side side in neighbours.Keys)
        {
            if(vertices[side].type != neighbours[side].vertices[Opposite(side)].type)
            {
                Debug.Log(String.Format("THIS side: {0} type: {1} ID: {2}", side, vertices[side].type, vertices[side].ID));
                Debug.Log(String.Format("NEIB side: {0} type: {1} ID: {2}", side, 
                    neighbours[side].vertices[Opposite(side)].type, neighbours[side].vertices[Opposite(side)].ID));
                Debug.Log("Sides types are not matching");
                //Print();
                //neighbours[side].Print();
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

    public void FindNext(TileScript tileScript, BoxCollider2D tileCollider)
    {
        tileCollider.size = new Vector3(3, 3, 0);

        int colliderMax = 9;
        ContactFilter2D contactFilter = new ContactFilter2D();
        Collider2D[] surroundings = new Collider2D[colliderMax];
        int colliderCount = tileCollider.OverlapCollider(contactFilter, surroundings);

        neighbours.Clear();

        for (int j = 0; j < colliderCount; j++)
        {
            GameObject tempObj = surroundings[j].gameObject;
            Vector3 direction = tempObj.transform.position - tileScript.gameObject.transform.position;

            if (Math.Abs(direction.sqrMagnitude - new Vector3(colliderSize.x, 0, 0).sqrMagnitude) <= difference)
            {
                direction = direction.normalized;

                if (Math.Abs(direction.y - 1.0) <= difference)
                {
                    neighbours.Add(Side.top, tempObj.GetComponent<TileScript>());
                }
                else if (Math.Abs(direction.x - 1.0) <= difference)
                {
                    neighbours.Add(Side.right, tempObj.GetComponent<TileScript>());
                }
                else if (Math.Abs(direction.y - (-1.0)) <= difference)
                {
                    neighbours.Add(Side.bottom, tempObj.GetComponent<TileScript>());
                }
                else if (Math.Abs(direction.x - (-1.0)) <= difference)
                {
                    neighbours.Add(Side.left, tempObj.GetComponent<TileScript>());
                }
            }
        }

        tileCollider.size = colliderSize;
    }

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

    public void Rotate()
    {
        Dictionary<Side, Vertice> temp = new Dictionary<Side, Vertice>();

        temp.Add(Side.top, vertices[Side.right]);
        temp.Add(Side.right, vertices[Side.bottom]);
        temp.Add(Side.bottom, vertices[Side.left]);
        temp.Add(Side.left, vertices[Side.top]);

        temp.Add(Side.top_left, vertices[Side.top_right]);
        temp.Add(Side.top_right, vertices[Side.bottom_right]);
        temp.Add(Side.bottom_right, vertices[Side.bottom_left]);
        temp.Add(Side.bottom_left, vertices[Side.top_left]);

        vertices = temp;

        transform.Rotate(Vector3.back * 90);
    }

    public void Place()
    {
        foreach (Side side in neighbours.Keys)
        {
            //connect each neigbour to the current tile 
            try
            {
                neighbours[side].neighbours.Add(Opposite(side), this);
            }
            catch(ArgumentException)
            {
                neighbours[side].neighbours[Opposite(side)] = this;
            }

            //connect vertices on the main sides (top, bottom, right, left)
            vertices[side].edges.Add(neighbours[side].vertices[Opposite(side)]); //this tile to neighbour
            neighbours[side].vertices[Opposite(side)].edges.Add(vertices[side]); //neighbour to this

            //connect this (new) tile to existing graphs
            //if a vertice already has a graph - skip
            if (vertices[side].graph == null)
            {
                vertices[side].graph = neighbours[side].vertices[side].graph;
                vertices[side].graph.AddVertice(vertices[side]);
            }
            else
            {
                if (vertices[side].graph.CompareTo(neighbours[side].vertices[Opposite(side)].graph) != 0)
                {
                    vertices[side].graph = neighbours[side].vertices[side].graph;
                    vertices[side].graph.AddVertice(vertices[side]);

                    //have to merge graphs 
                    neighbours[side].vertices[Opposite(side)].graph.Merge(vertices[side].graph);
                }
            }
        }

        //connect subsides (top_left etc.)

        if (neighbours.ContainsKey(Side.top))
        {
            if(vertices[Side.top].type != TileType.city)
            {
                //top side - left
                if (vertices[Side.top_left].type == neighbours[Side.top].vertices[Side.bottom_left].type)
                {
                    //connect vertices
                    vertices[Side.top_left].edges.Add(neighbours[Side.top].vertices[Side.bottom_left]); //this tile to neighbour
                    neighbours[Side.top].vertices[Side.bottom_left].edges.Add(vertices[Side.top_left]); //neighbour to this

                    //connect graphs
                    if (vertices[Side.top_left].graph == null)
                    {
                        vertices[Side.top_left].graph = neighbours[Side.top].vertices[Side.bottom_left].graph;
                        vertices[Side.top_left].graph.AddVertice(vertices[Side.top_left]);
                    }
                    else
                    {
                        if (vertices[Side.top_left].graph.CompareTo
                            (neighbours[Side.top].vertices[Side.bottom_left].graph) != 0)
                        {
                            vertices[Side.top_left].graph = neighbours[Side.top].vertices[Side.bottom_left].graph;
                            vertices[Side.top_left].graph.AddVertice(vertices[Side.top_left]);

                            //have to merge graphs 
                            neighbours[Side.top].vertices[Side.bottom_left].graph.Merge(vertices[Side.top_left].graph);
                        }
                    }
                }

                //top side - right
                if (vertices[Side.top_right].type == neighbours[Side.top].vertices[Side.bottom_right].type)
                {
                    //connect vertices
                    vertices[Side.top_right].edges.Add(neighbours[Side.top].vertices[Side.bottom_right]); //this tile to neighbour
                    neighbours[Side.top].vertices[Side.bottom_right].edges.Add(vertices[Side.top_right]); //neighbour to this

                    //connect graphs
                    if (vertices[Side.top_right].graph == null)
                    {
                        vertices[Side.top_right].graph = neighbours[Side.top].vertices[Side.bottom_right].graph;
                        vertices[Side.top_right].graph.AddVertice(vertices[Side.top_right]);
                    }
                    else
                    {
                        if (vertices[Side.top_right].graph.CompareTo
                            (neighbours[Side.top].vertices[Side.bottom_right].graph) != 0)
                        {
                            vertices[Side.top_right].graph = neighbours[Side.top].vertices[Side.bottom_right].graph;
                            vertices[Side.top_right].graph.AddVertice(vertices[Side.top_right]);

                            //have to merge graphs 
                            neighbours[Side.top].vertices[Side.bottom_right].graph.Merge(vertices[Side.top_right].graph);
                        }
                    }
                }
            }
        }

        if (neighbours.ContainsKey(Side.left) && vertices[Side.left].type != TileType.city)
        {
            //left side - top
            if (vertices[Side.top_left].type == neighbours[Side.left].vertices[Side.top_right].type)
            {
                //connect vertices
                vertices[Side.top_left].edges.Add(neighbours[Side.left].vertices[Side.top_right]); //this tile to neighbour
                neighbours[Side.left].vertices[Side.top_right].edges.Add(vertices[Side.top_left]); //neighbour to this

                //connect graphs
                if (vertices[Side.top_left].graph == null)
                {
                    vertices[Side.top_left].graph = neighbours[Side.left].vertices[Side.top_right].graph;
                    vertices[Side.top_left].graph.AddVertice(vertices[Side.top_left]);
                }
                else
                {
                    if (vertices[Side.top_left].graph.CompareTo
                        (neighbours[Side.left].vertices[Side.top_right].graph) != 0)
                    {
                        vertices[Side.top_left].graph = neighbours[Side.left].vertices[Side.top_right].graph;
                        vertices[Side.top_left].graph.AddVertice(vertices[Side.top_left]);

                        //have to merge graphs 
                        neighbours[Side.left].vertices[Side.top_right].graph.Merge(vertices[Side.top_left].graph);
                    }
                }
            }

            //left side - bottom
            if (vertices[Side.bottom_left].type == neighbours[Side.left].vertices[Side.bottom_right].type)
            {
                //connect vertices
                vertices[Side.bottom_left].edges.Add(neighbours[Side.left].vertices[Side.bottom_right]); //this tile to neighbour
                neighbours[Side.left].vertices[Side.bottom_right].edges.Add(vertices[Side.bottom_left]); //neighbour to this

                //connect graphs
                if (vertices[Side.bottom_left].graph == null)
                {
                    vertices[Side.bottom_left].graph = neighbours[Side.left].vertices[Side.bottom_right].graph;
                    vertices[Side.bottom_left].graph.AddVertice(vertices[Side.bottom_left]);
                }
                else
                {
                    if (vertices[Side.bottom_left].graph.CompareTo
                        (neighbours[Side.left].vertices[Side.bottom_right].graph) != 0)
                    {
                        vertices[Side.bottom_left].graph = neighbours[Side.left].vertices[Side.bottom_right].graph;
                        vertices[Side.bottom_left].graph.AddVertice(vertices[Side.bottom_left]);

                        //have to merge graphs 
                        neighbours[Side.left].vertices[Side.bottom_right].graph.Merge(vertices[Side.bottom_left].graph);
                    }
                }
            }
        }

        if (neighbours.ContainsKey(Side.bottom) && vertices[Side.bottom].type != TileType.city)
        {
            //bottom side - left
            if (vertices[Side.bottom_left].type == neighbours[Side.bottom].vertices[Side.top_left].type)
            {
                //connect vertices
                vertices[Side.bottom_left].edges.Add(neighbours[Side.bottom].vertices[Side.top_left]); //this tile to neighbour
                neighbours[Side.bottom].vertices[Side.top_left].edges.Add(vertices[Side.bottom_left]); //neighbour to this

                //connect graphs
                if (vertices[Side.bottom_left].graph == null)
                {
                    vertices[Side.bottom_left].graph = neighbours[Side.bottom].vertices[Side.top_left].graph;
                    vertices[Side.bottom_left].graph.AddVertice(vertices[Side.bottom_left]);
                }
                else
                {
                    if (vertices[Side.bottom_left].graph.CompareTo
                        (neighbours[Side.bottom].vertices[Side.top_left].graph) != 0)
                    {
                        vertices[Side.bottom_left].graph = neighbours[Side.bottom].vertices[Side.top_left].graph;
                        vertices[Side.bottom_left].graph.AddVertice(vertices[Side.bottom_left]);

                        //have to merge graphs 
                        neighbours[Side.bottom].vertices[Side.top_left].graph.Merge(vertices[Side.bottom_left].graph);
                    }
                }
            }

            //bottom side - right
            if (vertices[Side.top_right].type == neighbours[Side.bottom].vertices[Side.bottom_right].type)
            {
                //connect vertices
                vertices[Side.top_right].edges.Add(neighbours[Side.bottom].vertices[Side.bottom_right]); //this tile to neighbour
                neighbours[Side.bottom].vertices[Side.bottom_right].edges.Add(vertices[Side.top_right]); //neighbour to this

                //connect graphs
                if (vertices[Side.top_right].graph == null)
                {
                    vertices[Side.top_right].graph = neighbours[Side.bottom].vertices[Side.bottom_right].graph;
                    vertices[Side.top_right].graph.AddVertice(vertices[Side.top_right]);
                }
                else
                {
                    if (vertices[Side.top_right].graph.CompareTo
                        (neighbours[Side.bottom].vertices[Side.bottom_right].graph) != 0)
                    {
                        vertices[Side.top_right].graph = neighbours[Side.bottom].vertices[Side.bottom_right].graph;
                        vertices[Side.top_right].graph.AddVertice(vertices[Side.top_right]);

                        //have to merge graphs 
                        neighbours[Side.bottom].vertices[Side.bottom_right].graph.Merge(vertices[Side.top_right].graph);
                    }
                }
            }
        }

        if (neighbours.ContainsKey(Side.right) && vertices[Side.left].type != TileType.city)
        {
            //left side - bottom
            if (vertices[Side.bottom_right].type == neighbours[Side.right].vertices[Side.bottom_left].type)
            {
                //connect vertices
                vertices[Side.bottom_right].edges.Add(neighbours[Side.right].vertices[Side.bottom_left]); //this tile to neighbour
                neighbours[Side.right].vertices[Side.bottom_left].edges.Add(vertices[Side.bottom_right]); //neighbour to this

                //connect graphs
                if (vertices[Side.bottom_right].graph == null)
                {
                    vertices[Side.bottom_right].graph = neighbours[Side.right].vertices[Side.bottom_left].graph;
                    vertices[Side.bottom_right].graph.AddVertice(vertices[Side.bottom_right]);
                }
                else
                {
                    if (vertices[Side.bottom_right].graph.CompareTo
                        (neighbours[Side.right].vertices[Side.bottom_right].graph) != 0)
                    {
                        vertices[Side.bottom_right].graph = neighbours[Side.right].vertices[Side.bottom_left].graph;
                        vertices[Side.bottom_right].graph.AddVertice(vertices[Side.bottom_right]);

                        //have to merge graphs 
                        neighbours[Side.right].vertices[Side.bottom_left].graph.Merge(vertices[Side.bottom_right].graph);
                    }
                }
            }

            //right side - top
            if (vertices[Side.bottom_left].type == neighbours[Side.right].vertices[Side.bottom_right].type)
            {
                //connect vertices
                vertices[Side.bottom_left].edges.Add(neighbours[Side.right].vertices[Side.bottom_right]); //this tile to neighbour
                neighbours[Side.right].vertices[Side.bottom_right].edges.Add(vertices[Side.bottom_left]); //neighbour to this

                //connect graphs
                if (vertices[Side.bottom_left].graph == null)
                {
                    vertices[Side.bottom_left].graph = neighbours[Side.right].vertices[Side.bottom_right].graph;
                    vertices[Side.bottom_left].graph.AddVertice(vertices[Side.bottom_left]);
                }
                else
                {
                    if (vertices[Side.bottom_left].graph.CompareTo
                        (neighbours[Side.right].vertices[Side.bottom_right].graph) != 0)
                    {
                        vertices[Side.bottom_left].graph = neighbours[Side.right].vertices[Side.bottom_right].graph;
                        vertices[Side.bottom_left].graph.AddVertice(vertices[Side.bottom_left]);

                        //have to merge graphs 
                        neighbours[Side.right].vertices[Side.bottom_right].graph.Merge(vertices[Side.bottom_left].graph);
                    }
                }
            }
        }

        foreach(Side side in Sides())
        {
            if (vertices[side].graph == null)
            {
                //vertice is "hanging" and needs a graph
                vertices[side].graph = new Graph(vertices[side]);
                board.graphs.Add(vertices[side].graph);
            }
        }

        foreach (var ver in vertices.Values)
        {
              ver.DrawLines();
        }
    }
}