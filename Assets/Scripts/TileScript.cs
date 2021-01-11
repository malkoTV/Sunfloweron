using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TileScript : MonoBehaviour
{
    public static Board board;
    double difference = 0.1;
    //scriptable object

    public int index;
    public bool NotPlaced
    {
        get;
        private set;
    }

    public Dictionary<Side, TileScript> neighbours = new Dictionary<Side, TileScript>();

    BoxCollider2D tileCollider;
    Vector3 colliderSize;

    //vertices present on the tiles
    public Dictionary<Side, Vertice> vertices = new Dictionary<Side, Vertice>();
    
    void Start()
    {
        NotPlaced = true;
        tileCollider = GetComponent<BoxCollider2D>();
        colliderSize = tileCollider.size;
    }

    public void Initialize(Dictionary<Side, Vertice> vertices)
    {
        NotPlaced = true;
        this.vertices = vertices;
    }

    public bool CheckPlacement()
    {
        FindNext(this, tileCollider);

        bool flag = true;

        foreach(Side side in neighbours.Keys)
        {
            if(vertices[side].type != neighbours[side].vertices[Opposite(side)].type)
            {
                flag = false;
                return flag;
            }
        }
        return flag;
    }

    public void FindNext(TileScript tileScript, BoxCollider2D tileCollider)
    {
        tileCollider.size = new Vector3(3, 3, 0);

        int colliderMax = 9;
        ContactFilter2D contactFilter = new ContactFilter2D();
        Collider2D[] surroundings = new Collider2D[colliderMax];
        int colliderCount = tileCollider.OverlapCollider(contactFilter, surroundings);
        
        //Debug.Log("Count " + colliderCount);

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

    private static Side[] MainSides()
    {
        Side[] arr = { Side.top, Side.right, Side.bottom, Side.left };
        return arr;
    }

    private static Side[] SubSides()
    {
        Side[] arr = { Side.top_right, Side.bottom_right, Side.top_left, Side.bottom_left };
        return arr;
    }

    public void Rotate()
    {

    }

    public void Place()
    {
        foreach (Side side in neighbours.Keys)
        {
            //connect each neigbour to the current tile 
            neighbours[side].neighbours.Add(Opposite(side), this);

            //connect vertices on the main sides (top, bottom, right, left)
            vertices[side].edges.Add(neighbours[side].vertices[Opposite(side)]); //this tile to neigh
            neighbours[side].vertices[Opposite(side)].edges(vertices[side]); //neigh to this

            //connect this (new) tile to existing graphs
            //if a vertice already has a graph - skip
            if (vertices[side].graph == null)
            {
                vertices[side].graph = neighbours[side].vertices[side].graph;
                vertices[side].graph.AddVertice(vertices[side]);
            }
            else
            {
                //have to merge graphs
            }
            
        }

        //create new graphs for empty sides
        foreach(Side side in MainSides())
        {
            //if tile has no neighbor on this side
            if(!neighbours.ContainsKey(side))
            {
                //if the vertic on this side has no graph
                if (vertices[side].graph == null)
                {
                    //vertice is "hanging" and needs a graph
                    vertices[side].graph = new Graph(vertices[side]);
                    board.graphs.Add(vertices[side].graph);
                }
            }
        }

        //connect subsides (top_left etc.)
        //make new graphs for subsides
    }
}