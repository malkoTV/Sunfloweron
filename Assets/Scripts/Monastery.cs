using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monastery : Vertex
{
    public override bool isComplete { get { return (GetNeighbours() == 8); }}

    public override void InitInstance(Tile tile, GameObject dot)
    {
        base.InitInstance(tile, dot);

        type = TileType.monastery;

        graph = new Graph(this);
        Board.current.graphs.Add(graph);
    }

    private int GetNeighbours()
    {
        var surroundings = _tile.GetSurroundings();
        
        return surroundings.Count;
    }
}
