using System;
using System.Collections.Generic;
using System.Linq;
using Managers;

namespace Gameplay
{
    public class Graph : IComparable
    {
        #region Fields

        public readonly int ID;
        public readonly AreaType Type;
        public readonly List<Vertex> Vertices = new List<Vertex>();
        public readonly List<Meeple> Meeples = new List<Meeple>();
    
        private static int idGen = 2000;

        #endregion

        #region Constructors

        public Graph(Vertex firstVertex)
        {
            Vertices.Add(firstVertex);
            Type = firstVertex.Type;
            ID = idGen;
            idGen++;
        }
    
        #endregion

        #region Properties

        public bool IsTaken => Meeples.Count != 0;
        public bool IsComplete { get; private set; }
        public bool IsScored { get; private set; }

        #endregion

        #region Methods

        public void AddVertex(Vertex toAdd)
        {
            if(!Vertices.Contains(toAdd) && toAdd.Type == Type)
            {
                Vertices.Add(toAdd);
                CheckCompleteness();
            }
        }

        public void AddMeeple(Meeple meepleToAdd)
        {
            Meeples.Add(meepleToAdd);
        }

        public void Merge(Graph other)
        {
            for(int i = 0; i < Vertices.Count; i++)
            {
                Vertices[i].Graph = other;
            }

            other.Vertices.AddRange(this.Vertices);
            other.Meeples.AddRange(this.Meeples);
            GameManager.Current.board.Graphs.Remove(this);
        }

        private void CheckCompleteness()
        {
            IsComplete = Vertices.All(x => x.IsComplete);
        }
    
        #region Scoring

        public void Score(bool endGame)
        {
            if (!endGame && !IsComplete) return;

            IsScored = true;
        
            int score = Vertices.Count;

            switch (Type)
            {
                case AreaType.Field:
                    score = endGame ? ScoreCity() : ScoreCity() * 2;
                    break;
                case AreaType.Road:
                    score = ScoreRoad();
                    break;
                case AreaType.Yard:
                    score = endGame ? ScoreMonastery() : 9;
                    break;
                case AreaType.Meadow:
                    if(endGame) score = ScoreField();
                    break;
            }

            if(Meeples.Count == 0) return;

            var players = Meeples
                .GroupBy(x => x.Player)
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

            foreach (var meeple in Meeples)
            {
                meeple.Return();
            }
        }
    
        private int ScoreCity()
        {
            int score = Vertices.Count;
            var withShield = Vertices.FindAll(x => x.tile.Shield);
            score += withShield.Count;
            return score;
        }

        private int ScoreRoad()
        {
            return Vertices.Count;
        }

        private int ScoreMonastery()
        {
            //just get the surrounding tiles overlapping the collider 
            //+1 for the current tile
            //do only when the game is over
            int score = 0;
            if (Vertices.FirstOrDefault() is Monastery monastery)
            {
                score = monastery.NeighboursCount;
            }
            return score + 1;
        }

        private int ScoreField()
        {
            int score = 0;

            List<Graph> scoredGraphs = new List<Graph>();
        
            foreach (var vertex in Vertices)
            {
                Tile tile = vertex.tile;

                var tileVertices = tile.vertices
                    .Where(x => x.Value == vertex);

                foreach (var group in tileVertices)
                {
                    var sides = Tile.NextSides(group.Key);
                
                    if(sides == null) continue;

                    foreach (var side in sides)
                    {
                        var neibhVetex = tile.vertices[side];
                        if (neibhVetex.Type == AreaType.Field)
                        {
                            if (!scoredGraphs.Contains(neibhVetex.Graph))
                            {
                                if (neibhVetex.Graph.IsComplete)
                                {
                                    score += 3;
                                }
                        
                                scoredGraphs.Add(neibhVetex.Graph); 
                            }
                        }
                    }
                }
            }
        
            return score;
        }

        #endregion

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            Graph other = obj as Graph;
            if (other != null)
                return this.ID.CompareTo(other.ID);
            else
                throw new ArgumentException("Object is not a Graph");
        }

        #endregion

        #region Visualization

        public void Show()
        {
            foreach (var vertex in Vertices)
            {
                vertex.Show();
            }
        }

        public void Hide()
        {
            foreach (var vertex in Vertices)
            {
                vertex.Hide();
            }
        }

        public void Select()
        {
            foreach (var vertex in Vertices)
            {
                vertex.Select();
            }
        }

        public void Deselect()
        {
            foreach (var vertex in Vertices)
            {
                vertex.Deselect();
            }
        }

        #endregion
    }
}
