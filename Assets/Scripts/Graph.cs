using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using Debug = Carcassonne.Debug;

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
            if (!vert.IsComplete())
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

    public void Score(bool endGame)
    {
        if (!endGame && !IsComplete()) return;
        
        int score = vertices.Count;

        switch (type)
        {
            case TileType.city:
                score = endGame ? ScoreCity() : ScoreCity() * 2;
                break;
            case TileType.road:
                score = ScoreRoad();
                break;
            case TileType.monastery:
                score = endGame ? ScoreMonastery() : 9;
                break;
            case TileType.field:
                if(endGame) score = ScoreField();
                break;
        }

        if(meeples.Count == 0) return;

            var players = meeples
            .GroupBy(x => x.player)
            .OrderByDescending(grp => grp.Count());

        int maxMeeples = players.Max(x => x.Count());
        List<Player> playersForScoring = new List<Player>(); 

        foreach (var group in players)
        {
            if (group.Count() == maxMeeples)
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
    
    private int ScoreCity()
    {
        int score = vertices.Count;
        var withShield = vertices.FindAll(x => x._tile.shield);
        score += withShield.Count;
        return score;
    }

    private int ScoreRoad()
    {
        return vertices.Count;
    }

    private int ScoreMonastery()
    {
        //just get the surrounding tiles overlapping the collider 
        //+1 for the current tile
        //do only when the game is over
        int score = 0;
        if (vertices.FirstOrDefault() is Monastery monastery)
        {
            score = monastery.GetNeighboursCount();
        }
        return score + 1;
    }

    private int ScoreField()
    {
        int score = 0;

        List<Graph> scoredGraphs = new List<Graph>();
        
        foreach (var vertex in vertices)
        {
            Tile tile = vertex._tile;

            var tileVertices = tile.vertices
                .Where(x => x.Value == vertex);

            foreach (var group in tileVertices)
            {
                var sides = Tile.NextSides(group.Key);
                
                if(sides == null) continue;

                foreach (var side in sides)
                {
                    var neibhVetex = tile.vertices[side];
                    if (neibhVetex.type == TileType.city)
                    {
                        if (!scoredGraphs.Contains(neibhVetex.graph))
                        {
                            if (neibhVetex.graph.IsComplete())
                            {
                                score += 3;
                            }
                        
                            scoredGraphs.Add(neibhVetex.graph); 
                        }
                    }
                }
            }
        }
        
        return score;
    }
}
