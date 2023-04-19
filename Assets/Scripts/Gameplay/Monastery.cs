using Managers;

namespace Gameplay
{
    public class Monastery : Vertex
    {
        #region Constructors

        public Monastery()
        {
            type = AreaType.Yard;
        }
        
        #endregion

        #region Properties

        public override bool IsComplete
        {
            get {
                var neighbours = tile.Neighbours;

                int count = neighbours.Count;

                if (count < 4) return false;

                if (neighbours.ContainsKey(Tile.Side.Top))
                {
                    var topNeighbour = tile.Neighbours[Tile.Side.Top];

                    if (topNeighbour.Neighbours.ContainsKey(Tile.Side.Left))
                    {
                        count++;
                    }
                    else
                    {
                        return false;
                    }

                    if (topNeighbour.Neighbours.ContainsKey(Tile.Side.Right))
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

                if (neighbours.ContainsKey(Tile.Side.Bottom))
                {
                    var topNeighbour = tile.Neighbours[Tile.Side.Bottom];

                    if (topNeighbour.Neighbours.ContainsKey(Tile.Side.Left))
                    {
                        count++;
                    }
                    else
                    {
                        return false;
                    }

                    if (topNeighbour.Neighbours.ContainsKey(Tile.Side.Right))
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
            }
        }

        public int NeighboursCount
        {
            get
            {
                var neighbours = tile.Neighbours;
        
                int count = neighbours.Count;

                if (neighbours.ContainsKey(Tile.Side.Top))
                {
                    var topNeibh = tile.Neighbours[Tile.Side.Top];
            
                    if (topNeibh.Neighbours.ContainsKey(Tile.Side.Left))
                    {
                        count++;
                    }
            
                    if (topNeibh.Neighbours.ContainsKey(Tile.Side.Right))
                    {
                        count++;
                    }
                }
        
                if (neighbours.ContainsKey(Tile.Side.Bottom))
                {
                    var topNeibh = tile.Neighbours[Tile.Side.Bottom];
            
                    if (topNeibh.Neighbours.ContainsKey(Tile.Side.Left))
                    {
                        count++;
                    }
            
                    if (topNeibh.Neighbours.ContainsKey(Tile.Side.Right))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        #endregion

        #region Methods

        public override void InitInstance(Tile tile)
        {
            base.InitInstance(tile);

            Graph = new Graph(this);
            GameManager.Current.board.Graphs.Add(Graph);
        }

        #endregion
    }
}
