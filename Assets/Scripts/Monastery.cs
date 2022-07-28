using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monastery : Vertex
{
    public override bool IsComplete { get { return (GetNeighboursCount() == 8); }}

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
        var surroundings = _tile.GetSurroundings();
        return surroundings.Count;
    }
}
