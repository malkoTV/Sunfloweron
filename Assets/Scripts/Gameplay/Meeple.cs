using Managers;
using UnityEngine;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    public class Meeple : MonoBehaviour
    {
        #region Fields

        public GameObject outline;
    
        private Tile tile;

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
        
            objectDrag.Initialize(GameManager.Current.board.GridSize / 2f, OnMoved);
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
            Vertex = DetectVertex();
            GameManager.Current.board.vertexIndicator.UpdateVertexText(
                Vertex != null ? Vertex.Type.ToString() : "");
        }
    
        public bool CheckPlacement()
        {
            //get the Vertex
            Vertex = DetectVertex();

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
            //get the right vertex - needed for online
            Vertex = DetectVertex();
            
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

        private Vertex DetectVertex()
        {
            Vector3 localPos = transform.position - tile.transform.position;
            Tile.Side side = Tile.Side.Center;

            bool vertexDetected = false;
        
            //get the position on the tile
            foreach (var pair in Tile.Positions)
            {
                Vector3 direction = (Vector3)pair.Value - localPos;
            
                if (direction.sqrMagnitude <= Tile.Difference)
                {
                    side = pair.Key;
                    vertexDetected = true;
                    break;
                }
            }

            if (!vertexDetected)
            {
                return null;
            }

            if (!tile.vertices.ContainsKey(side))
            {
                return null;
            }
        
            return tile.vertices[side];
        }

        #endregion
    }
}
