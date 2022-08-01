using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monastery : Vertex
{
    public override bool IsComplete()
    {
        var neighbours = _tile.neighbours;
        
        int count = neighbours.Count;

        if (count < 4) return false;

        if (neighbours.ContainsKey(Side.top))
        {
            var topNeibh = _tile.neighbours[Side.top];
            
            if (topNeibh.neighbours.ContainsKey(Side.left))
            {
                count++;
            }
            else
            {
                return false;
            }
            
            if (topNeibh.neighbours.ContainsKey(Side.right))
            {
                count++;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        
        if (neighbours.ContainsKey(Side.bottom))
        {
            var topNeibh = _tile.neighbours[Side.bottom];
            
            if (topNeibh.neighbours.ContainsKey(Side.left))
            {
                count++;
            }
            else
            {
                return false;
            }
            
            if (topNeibh.neighbours.ContainsKey(Side.right))
            {
                count++;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        return count == 8;
        
        //return (GetNeighboursCount() == 8);
    }

    public Monastery()
    {
        type = TileType.monastery;
    }
    
    public override void InitInstance(Tile tile, GameObject dot)
    {
        base.InitInstance(tile, dot);

        graph = new Graph(this);
        GameManager.current.board.graphs.Add(graph);
    }
    
    public override void InitInstance(Tile tile)
    {
        base.InitInstance(tile);

        graph = new Graph(this);
        GameManager.current.board.graphs.Add(graph);
    }

    public int GetNeighboursCount()
    {
        var neighbours = _tile.neighbours;
        
        int count = neighbours.Count;

        if (neighbours.ContainsKey(Side.top))
        {
            var topNeibh = _tile.neighbours[Side.top];
            
            if (topNeibh.neighbours.ContainsKey(Side.left))
            {
                count++;
            }
            
            if (topNeibh.neighbours.ContainsKey(Side.right))
            {
                count++;
            }
        }
        
        if (neighbours.ContainsKey(Side.bottom))
        {
            var topNeibh = _tile.neighbours[Side.bottom];
            
            if (topNeibh.neighbours.ContainsKey(Side.left))
            {
                count++;
            }
            
            if (topNeibh.neighbours.ContainsKey(Side.right))
            {
                count++;
            }
        }

        return count;

        /*
        var surroundings = _tile.GetSurroundings();
        return surroundings.Count;*/
    }
}
