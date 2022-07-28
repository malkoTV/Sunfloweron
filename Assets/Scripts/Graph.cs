using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class Graph : IComparable
{
    private static int idGen = 2000;
    public int ID;
    public TileType type;
    public List<Vertex> vertices = new List<Vertex>();
    public List<Meeple> meeples = new List<Meeple>();
    
    public bool IsTaken { get { return (meeples.Count != 0); }}
    public bool IsScored { get; private set; }

    public Graph(Vertex first)
    {
        vertices.Add(first);
        type = first.type;
        ID = idGen;
        idGen++;
    }

    public int CompareTo(object obj)
    {
        if (obj == null) return 1;

        Graph other = obj as Graph;
        if (other != null)
            return this.ID.CompareTo(other.ID);
        else
            throw new ArgumentException("Object is not a Graph");
    }

    public bool IsComplete()
    {
        foreach (Vertex vert in vertices)
        {
            if (!vert.IsComplete)
            {
                //Debug.Log("graph is not complete. ID " + ID);
                //Debug.Log(String.Format("Vertice count {0} maxcount {1}", vert.edges.Count, vert.edgeCount));
                return false;
            }
        }
        return true;
    }

    public void AddVertice(Vertex toAdd)
    {
        if(!vertices.Contains(toAdd) && toAdd.type == type)
        {
            vertices.Add(toAdd);
        }
    }

    public void Merge(Graph other)
    {
        for(int i = 0; i < vertices.Count; i++)
        {
            vertices[i].graph = other;
        }

        for (int i = 0; i < meeples.Count; i++)
        {
            meeples[i].graph = other;
        }

        other.vertices.AddRange(this.vertices);
        other.meeples.AddRange(this.meeples);
        GameManager.current.board.graphs.Remove(this);
    }

    public void Score()
    {
        int score = vertices.Count;

        switch (type)
        {
            case TileType.city:
                score *= 2;
                var withShield = vertices.FindAll(x => x._tile.shield);
                score += withShield.Count;
                break;
            case TileType.road:
                break;
            case TileType.monastery:
                score = 9;
                break;
        }

        var players = meeples
            .GroupBy(x => x.player)
            .OrderByDescending(grp => grp.Count());

        int maxMeeples = 0;
        List<Player> playersForScoring = new List<Player>(); 
        playersForScoring.Add(players.First().Key);
        
        foreach (var group in players)
        {
            if (group.Count() > maxMeeples)
            {
                maxMeeples = group.Count();
            }
            else if(group.Count() == maxMeeples)
            {
                playersForScoring.Add(group.Key);
            }
        }

        foreach (var player in playersForScoring)
        {
            player.AddPoints(score);
        }

        foreach (var meeple in meeples)
        {
            meeple.ReturnMeeple();
        }
        
        IsScored = true;
    }

    public void ScoreEndGame()
    {
        //todo score end game
    }
}
