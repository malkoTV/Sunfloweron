using System.Linq;
using Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    public class Meeple : MonoBehaviour
    {
        #region Fields

        public GameObject outline;
    
        public Tile tile;

        private SpriteRenderer sr;
        private ObjectDrag objectDrag;

        #endregion

        #region Properties
    
        public Player Player { get; private set; }
        public Vertex Vertex { get; private set; }
        public bool IsPlaced { get; private set; }

        #endregion

        #region Unity Methods
    
        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            objectDrag = GetComponent<ObjectDrag>();
        
            objectDrag.Initialize(OnMoved);
        }

        #endregion

        #region Methods
    
        public void InitInstance(Player player, Tile tile)
        {
            Player = player;
            sr.color = player.Color;

            this.tile = tile;
        }

        public void OnMoved()
        {
            GameManager.Current.board.OnMeepleMoved();
            
            UpdateVertexInfo();
        }

        public void UpdateVertexInfo()
        {
            Vertex = FindClosestVertex();
            GameManager.Current.board.vertexTypeIndicator.UpdateVertexText(
                Vertex != null ? Vertex.Type.ToString() : "");
        }

        public void SnapToClosest()
        {
            UpdateVertexInfo();
            transform.position = Vertex.transform.position;
        }
    
        public bool CheckPlacement()
        {
            //get the Vertex
            Vertex = FindClosestVertex();

            if (Vertex == null)
            {
                Debug.LogInGame("Placement point is not valid");
                return false;
            }
        
            //check if the graph on it is not taken
            if (Vertex.Graph.IsTaken)
            {
                Debug.LogInGame("This territory is already taken");
                return false;
            }
        
            return true;
        }

        public void Place()
        {
            if(IsPlaced) return;
            
            //get the right vertex - needed for online
            Vertex = FindClosestVertex();
            
            Player.TakeMeeple();
            Vertex.AddMeeple(this);
        
            Destroy(objectDrag);
        
            IsPlaced = true;
        }
    
        public void Return()
        {
            Player.ReturnMeeple();
            Destroy(gameObject);
        }
        
        public void Deselect()
        {
            if (outline != null)
            {
                Destroy(outline);
            }
        }

        public Vertex FindClosestVertex()
        {
            double minDist = (tile.Vertices.First().transform.position 
                              - transform.position).sqrMagnitude;
            Vertex closest = tile.Vertices.First();

            for (int i = 1; i < tile.Vertices.Count; i++)
            {
                Vertex vertex = tile.Vertices.ElementAt(i);
                double magnitude = (vertex.transform.position - transform.position).sqrMagnitude;

                if (magnitude < minDist)
                {
                    minDist = magnitude;
                    closest = vertex;
                }
            }

            return closest;
        }

        #endregion
    }
}
