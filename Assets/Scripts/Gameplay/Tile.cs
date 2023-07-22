using System;
using System.Collections.Generic;
using System.Linq;
using Managers;
using Sirenix.OdinInspector;
using UnityEngine;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    public class Tile : SerializedMonoBehaviour
    {
        #region Fields

        public static readonly double Difference = 0.05;
        private static Vector3 colliderSize;
    
        public bool shield;
        public SerializableDictionary<Side, Vertex> vertices = new SerializableDictionary<Side, Vertex>();
        public readonly Dictionary<Side, Tile> Neighbours = new Dictionary<Side, Tile>();

        public BoxCollider2D tileCollider;
        public GameObject outline;
        public ObjectDrag objectDrag;

        #endregion

        #region Properties

        public int Index { get; private set; }

        public bool Placed { get; private set; }

        public bool Shield
        {
            get => shield;
            private set => shield = value;
        }

        public HashSet<Vertex> Vertices => vertices.Values.ToHashSet();
        
        public int Rotation { get; private set; }

        #endregion

        public enum Side
        {
            Top,
            Bottom,
            Left,
            Right,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight,
            Center
        }

        #region Unity Methods
    
        void Awake()
        {
            tileCollider = GetComponent<BoxCollider2D>();
            colliderSize = tileCollider.size;
        }

        void Start()
        {
            objectDrag = GetComponent<ObjectDrag>();
            objectDrag.Initialize(GameManager.Current.board.GridSize);
            HideVertices();
        }

        #endregion

        #region Methods

        public void InitInstance(int i)
        {
            Index = i;
        
            foreach (var key in vertices.Keys)
            {
                if (!vertices[key].Initialized)
                {
                    vertices[key].InitInstance(this);
                }
            }
        }
    
        public void Rotate()
        {
            //COUNTERCLOCKWISE
            /*
        SerializableDictionary<Side, Vertex> temp = new SerializableDictionary<Side, Vertex>();

        temp.Add(Side.top, vertices[Side.right]);
        temp.Add(Side.right, vertices[Side.bottom]);
        temp.Add(Side.bottom, vertices[Side.left]);
        temp.Add(Side.left, vertices[Side.top]);

        temp.Add(Side.top_left, vertices[Side.top_right]);
        temp.Add(Side.top_right, vertices[Side.bottom_right]);
        temp.Add(Side.bottom_right, vertices[Side.bottom_left]);
        temp.Add(Side.bottom_left, vertices[Side.top_left]);
        
        temp.Add(Side.center, vertices[Side.center]);

        vertices = temp;

        transform.Rotate(Vector3.forward * 90);*/
        
            //CLOCKWISE
            SerializableDictionary<Side, Vertex> temp = new SerializableDictionary<Side, Vertex>();

            temp.Add(Side.Top, vertices[Side.Left]);
            temp.Add(Side.Right, vertices[Side.Top]);
            temp.Add(Side.Bottom, vertices[Side.Right]);
            temp.Add(Side.Left, vertices[Side.Bottom]);

            temp.Add(Side.TopLeft, vertices[Side.BottomLeft]);
            temp.Add(Side.TopRight, vertices[Side.TopLeft]);
            temp.Add(Side.BottomRight, vertices[Side.TopRight]);
            temp.Add(Side.BottomLeft, vertices[Side.BottomRight]);

            if (vertices.ContainsKey(Side.Center))
            {
                temp.Add(Side.Center, vertices[Side.Center]);
            }

            vertices = temp;

            transform.Rotate(Vector3.back * 90);
            Rotation += 1;
            Rotation %= 4;
        }

        public List<Vector3> NextAvailablePositions()
        {
            List<Vector3> positions = new List<Vector3>();
            
            foreach (var side in MainSides())
            {
                if (!Neighbours.Keys.Contains(side))
                {
                    positions.Add(NextPosition(side));
                }
            }

            return positions;
        }

        public bool CheckPlacementAt(Vector3 pos)
        {
            Vector3 originalPos = transform.position;
            transform.position = pos;

            bool canBePlaced = false;

            for (int i = 0; i < 4; i++)
            {
                if (!canBePlaced)
                {
                    canBePlaced = CheckPlacement();
                }
                
                Rotate();
            }
            
            // restore the original position
            //Rotate();
            transform.position = originalPos;

            return canBePlaced;
        }

        public bool CheckPlacement(bool logInGame = false)
        {
            FindNext();
        
            if(Neighbours.Keys.Count == 0)
            {
                if(logInGame) Debug.LogInGame("No neighbours");
                return false;
            }
        
            if (Neighbours.ContainsKey(Side.Center))
            {
                if(logInGame) Debug.LogInGame("Overlapping another tile");
                return false;
            }
        
            foreach(Side side in Neighbours.Keys)
            {
                if(vertices[side].Type != Neighbours[side].vertices[Opposite(side)].Type)
                {
                    if(logInGame) Debug.LogInGame("Sides types do not match!");
                    return false;
                }
            }

            return true;
        }
    
        public void Place()
        {
            if(Placed) return;

            //find the neighbors - needed for online
            FindNext();
            
            foreach (Side side in Neighbours.Keys)
            {
                //connect each neighbour to the current tile 
                if (Neighbours[side].Neighbours.ContainsKey(Opposite(side)))
                {
                    Neighbours[side].Neighbours.Add(Opposite(side), this);
                }
                else
                {
                    Neighbours[side].Neighbours[Opposite(side)] = this;
                }

                ConnectVertices(vertices[side], Neighbours[side].vertices[Opposite(side)]);
            }

            foreach (var side in Neighbours.Keys)
            {
                if (vertices[side].Type == AreaType.Road)
                {
                    foreach (var opposite in OppositeSubSidesInDir(side))
                    {
                        var adjacent = SubSideInDir(side, opposite);
                    
                        ConnectVertices(vertices[adjacent], Neighbours[side].vertices[opposite]);
                    }
                }
            }

            foreach(Side side in Sides())
            {
                if (vertices[side].Graph == null)
                {
                    //vertex is "hanging" and needs a graph
                    vertices[side].Graph = new Graph(vertices[side]);
                    GameManager.Current.board.Graphs.Add(vertices[side].Graph);
                }
            }
        
            Destroy(objectDrag);
        
            Placed = true;
        }

        private List<Collider2D> GetSurroundings()
        {
            tileCollider.size = new Vector3(4, 4, 0);

            ContactFilter2D contactFilter = new ContactFilter2D();
            contactFilter.SetLayerMask(LayerMask.GetMask("Tiles"));
            contactFilter.useLayerMask = true;
            List<Collider2D> surroundings = new List<Collider2D>(9);
            tileCollider.OverlapCollider(contactFilter, surroundings);

            tileCollider.size = colliderSize;

            return surroundings;
        }
    
        private void FindNext()
        {
            Neighbours.Clear();

            var surroundings = GetSurroundings();

            for (int j = 0; j < surroundings.Count; j++)
            {
                GameObject tempObj = surroundings[j].gameObject;
            
                if (!tempObj.CompareTag("Tile"))
                {
                    continue;
                }
                
                Vector3 direction = tempObj.transform.position - gameObject.transform.position;

                if (Math.Abs(direction.sqrMagnitude - new Vector3(colliderSize.x, 0, 0).sqrMagnitude) <= Difference)
                {
                    direction = direction.normalized;

                    if (Math.Abs(direction.y - 1.0) <= Difference)
                    {
                        Neighbours.Add(Side.Top, tempObj.GetComponent<Tile>());
                    }
                    else if (Math.Abs(direction.x - 1.0) <= Difference)
                    {
                        Neighbours.Add(Side.Right, tempObj.GetComponent<Tile>());
                    }
                    else if (Math.Abs(direction.y - (-1.0)) <= Difference)
                    {
                        Neighbours.Add(Side.Bottom, tempObj.GetComponent<Tile>());
                    }
                    else if (Math.Abs(direction.x - (-1.0)) <= Difference)
                    {
                        Neighbours.Add(Side.Left, tempObj.GetComponent<Tile>());
                    }
                }
           
                if(Math.Abs(direction.x) <= Difference && 
                   Math.Abs(direction.y) <= Difference)
                {
                    if (!Neighbours.ContainsKey(Side.Center))
                    {
                        Neighbours.Add(Side.Center, tempObj.GetComponent<Tile>());
                    }
                }
            }
        }

        private Vector3 NextPosition(Side side)
        {
            Vector3 pos = transform.position;
            
            switch (side)
            {
                case Side.Top:
                    pos.y += colliderSize.y;
                    break;
                case Side.Left:
                    pos.x -= colliderSize.x;
                    break;
                case Side.Right:
                    pos.x += colliderSize.x;
                    break;
                case Side.Bottom:
                    pos.y -= colliderSize.y;
                    break;
                default:
                    break;
            }

            return pos;
        }
    
        private void ConnectVertices(Vertex v1, Vertex v2)
        {
            v1.AddEdge(v2); //this tile to neighbour
            v2.AddEdge(v1); //neighbour to this

            //connect this (new) tile to existing graphs
            //if a Vertex already has a graph - skip
            if (v1.Graph == null)
            {
                v1.Graph = v2.Graph;
                v1.Graph.AddVertex(v1);
            }
            else
            {
                if (v1.Graph.CompareTo(v2.Graph) != 0)
                {
                    //have to merge graphs 
                    v2.Graph.Merge(v1.Graph);
                }
            }
        }
        
        #endregion
    
        #region Sides Utils
    
        private static Side Opposite(Side side)
        {
            switch (side)
            {
                case Side.Top: return Side.Bottom;
                case Side.Right: return Side.Left;
                case Side.Bottom: return Side.Top;
                case Side.Left: return Side.Right;
                default: return Side.Top;
                //throw an exception
            }
        }

        public static Side[] OppositeSubSidesInDir(Side side)
        {
            switch (side)
            {
                case Side.Top: return new []{Side.BottomLeft, Side.BottomRight};
                case Side.Bottom: return new []{Side.TopLeft, Side.TopRight};
                case Side.Left: return new[]{Side.TopRight, Side.BottomRight};
                case Side.Right: return new []{Side.TopLeft, Side.BottomLeft};
                default: return null;
                //throw an exception
            }
        }

        private static Side SubSideInDir(Side mainSub, Side subSide)
        {
            switch (mainSub)
            {
                case Side.Top:
                    switch (subSide)
                    {
                        case Side.BottomLeft:
                            return Side.TopLeft;
                        case Side.BottomRight:
                            return Side.TopRight;
                    }
                    break;
                case Side.Bottom:
                    switch (subSide)
                    {
                        case Side.TopLeft:
                            return Side.BottomLeft;
                        case Side.TopRight:
                            return Side.BottomRight;
                    }
                    break;
                case Side.Left:
                    switch (subSide)
                    {
                        case Side.TopRight:
                            return Side.TopLeft;
                        case Side.BottomRight:
                            return Side.BottomLeft;
                    }
                    break;
                case Side.Right:
                    switch (subSide)
                    {
                        case Side.TopLeft:
                            return Side.TopRight;
                        case Side.BottomLeft:
                            return Side.BottomRight;
                    }
                    break;
                //throw an exception
            }

            return Side.Top;
        }

        public static Side[] Sides()
        {
            Side[] arr = { Side.Top, Side.Right, Side.Bottom, Side.Left,
                Side.TopRight, Side.BottomRight, Side.TopLeft, Side.BottomLeft };
            return arr;
        }

        public static Side[] MainSides()
        {
            Side[] arr = { Side.Top, Side.Right, Side.Bottom, Side.Left };
            return arr;
        }

        public static Side[] SubSides()
        {
            Side[] arr = { Side.TopRight, Side.BottomRight, Side.TopLeft, Side.BottomLeft };
            return arr;
        }

        public static Side[] NextSides(Side side)
        {
            switch (side)
            {
                case Side.Top: return new []{Side.TopLeft, Side.TopRight};
                case Side.Bottom: return new []{Side.BottomLeft, Side.BottomRight};
                case Side.Left: return new []{Side.TopLeft, Side.BottomLeft};
                case Side.Right: return new[]{Side.TopRight, Side.BottomRight};
            
                case Side.TopLeft: return new []{Side.Top, Side.Left};
                case Side.TopRight: return new []{Side.Top, Side.Right};
                case Side.BottomLeft: return new []{Side.Bottom, Side.Left};
                case Side.BottomRight: return new[]{Side.Bottom, Side.Right};
            
                default: return null;
                //throw an exception
            }
        }

        #endregion

        #region Visualization
        
        public void ShowVertices()
        {
            foreach (var vert in Vertices)
            {
                vert.gameObject.SetActive(true);
            }
        }

        public void HideVertices()
        {
            foreach (var vert in Vertices)
            {
                vert.gameObject.SetActive(false);
            }
        }

        public void ShowAvailableVertices()
        {
            foreach (var vertex in Vertices)
            {
                vertex.ShowAvailable();
            }
        }

        public void HideAvailableVertices()
        {
            foreach (var vertex in Vertices)
            {
                vertex.HideAvailable();
            }
        }

        public void Deselect()
        {
            try
            {
                Destroy(outline);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            HideAvailableVertices();
        }
        
        #endregion
    }
}