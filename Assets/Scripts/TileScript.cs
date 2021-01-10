using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TileScript : MonoBehaviour
{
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

    public void Rotate()
    {

    }

    public void Place()
    {
        int i = 0;

        foreach (Side side in neighbours.Keys)
        {
            vertices[side].graph = neighbours[side].vertices[Opposite(side)].graph;
            vertices[side].edges.Add(neighbours[side].vertices[Opposite(side)]);

            switch (side)
            {
                case Side.top:
                    vertices[Side.top_right].graph = neighbours[side].vertices[Side.bottom_right].graph;
                    vertices[Side.top_right].edges.Add(neighbours[side].vertices[Side.bottom_right]);
                    vertices[Side.top_left].graph = neighbours[side].vertices[Side.bottom_left].graph;
                    vertices[Side.top_left].edges.Add(neighbours[side].vertices[Side.bottom_left]);
                    break;
                case Side.right:
                    vertices[Side.top_right].graph = neighbours[side].vertices[Side.top_left].graph;
                    vertices[Side.top_right].edges.Add(neighbours[side].vertices[Side.top_left]);
                    vertices[Side.bottom_right].graph = neighbours[side].vertices[Side.bottom_left].graph;
                    vertices[Side.bottom_right].edges.Add(neighbours[side].vertices[Side.bottom_left]);
                    break;
                case Side.bottom:
                    vertices[Side.bottom_right].graph = neighbours[side].vertices[Side.top_right].graph;
                    vertices[Side.bottom_right].edges.Add(neighbours[side].vertices[Side.top_right]);
                    vertices[Side.bottom_left].graph = neighbours[side].vertices[Side.top_left].graph;
                    vertices[Side.bottom_left].edges.Add(neighbours[side].vertices[Side.top_left]);
                    break;
                case Side.left:
                    vertices[Side.top_left].graph = neighbours[side].vertices[Side.top_right].graph;
                    vertices[Side.top_left].edges.Add(neighbours[side].vertices[Side.top_left]);
                    vertices[Side.bottom_left].graph = neighbours[side].vertices[Side.bottom_right].graph;
                    vertices[Side.bottom_left].edges.Add(neighbours[side].vertices[Side.bottom_right]);
                    break;
            }
        }
    }
}