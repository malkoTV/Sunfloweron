using System;
using System.Collections.Generic;
using System.Linq;
using Managers;
using UnityEngine;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    public class Board : MonoBehaviour
    {
        #region Fields

        private static float speed = 15.0f;
        
        //debug
        [Range(0, 23)] public int tileNum;
        
        //vertex indicator
        public VertexIndicator vertexIndicator;
        
        public GameObject meeplePrefab;
        
        public GameObject[] tileObjects;
        
        public GameObject currentTileObject;
        private Tile currentTile;
        private GameObject currentMeepleObject;
        private Meeple currentMeeple;        

        #endregion

        #region Properties

        public Vector3 GridSize { get; private set; }
        
        public CardDeck Deck { get; set; }

        public List<Graph> Graphs { get; } = new List<Graph>();

        #endregion

        public void Initialize()
        {
            var tileCollider = tileObjects[0].GetComponent<BoxCollider2D>();
            GridSize = tileCollider.size;
        }

        #region Unity Methods

        private void Awake()
        {
            Deck = new CardDeck();
            Deck.Shuffle();
        }

        private void Start()
        {
            //init 19 tile 
        
            Tile firstTile = tileObjects[0].GetComponent<Tile>();
            firstTile.InitInstance(19);

            foreach (var vertex in firstTile.vertices.Values.Distinct().ToList())
            {
                vertex.Graph = new Graph(vertex);
                Graphs.Add(vertex.Graph);
            }
        
            Destroy(firstTile.outline);

            vertexIndicator.Disable();
        }

        void Update()
        {
            /*
        if (currentTileObject != null)
        {
            if (!_currentTile.IsPlaced)
            {
                StepMove(currentTileObject, gridSize);
            }
        }

        if (currentMeepleObject != null)
        {
            if (!_currentMeeple.IsPlaced)
            {
                StepMove(currentMeepleObject, gridSize / 2f);
            }
        }*/
        }

        #endregion

        #region Movement

        private void Move(GameObject obj)
        {
            Vector3 position = obj.transform.position;
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");

            if (horizontalInput != 0)
            {
                position.x += horizontalInput * speed * Time.deltaTime;
            }
            if (verticalInput != 0)
            {
                position.y += verticalInput * speed * Time.deltaTime;
            }

            obj.transform.position = position;
        }
    
        private void StepMove(GameObject obj, Vector3 colliderSize)
        {
            Vector3 position = obj.transform.position;
        
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                position.y += colliderSize.x;
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                position.y -= colliderSize.x;
            }
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                position.x += colliderSize.x;
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                position.x -= colliderSize.x;
            }
        
            obj.transform.position = position;
        }

        #endregion

        #region Tile Placement
    
        public void PullTile()
        {
            GameObject tilePrefab = Deck.GetTile();   
            //GameObject tilePrefab = cardDeck.GetTile(tileNum);
            Vector3 pos = (Vector2) Camera.main.transform.position;
            currentTileObject = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
            currentTile = currentTileObject.GetComponent<Tile>();
        
            int idx = Int32.Parse(tilePrefab.name);
            currentTile.InitInstance(idx);
        
            GameManager.Current.MoveToNextState();
        }

        public void RotateTile()
        {
            currentTile.Rotate();
        }

        public void PlaceTile()
        {
            if (currentTile.CheckPlacement())
            {
                //Debug.Log("Can be placed");
                currentTile.Place();
            
                AudioManager.PlaySound("IsPlaced");
            
                Debug.Log($"{GameManager.Current.CurrentPlayer.Name} placed the tile");
            
                GameManager.Current.MoveToNextState();
            }
            else
            {
                //show text - tile cannot be placed
                //Print the reasons
                AudioManager.PlaySound("Failed");
                Debug.Log("Cannot be placed!");
            }
        }

        public void TossTile()
        {
            Destroy(currentTileObject);
            currentTileObject = null;
            Debug.Log($"{GameManager.Current.CurrentPlayer.Name} tossed the tile");
            GameManager.Current.MoveToNextState();
        }
    
        public void RedrawTile()
        {
            Destroy(currentTileObject);
            Deck.ReturnTile(currentTile.Index);
        
            currentTileObject = Instantiate(Deck.GetTile(), transform);
            currentTile = currentTileObject.GetComponent<Tile>();
        }
    
        #endregion

        #region Meeple Placement

        public void PullMeeple()
        {
            currentMeepleObject = Instantiate(meeplePrefab, 
                currentTileObject.transform.position, Quaternion.identity, transform);
            currentMeeple = currentMeepleObject.GetComponent<Meeple>();

            currentMeeple.InitInstance(GameManager.Current.CurrentPlayer, currentTile);
        
            currentMeeple.OnMoved();
        
            GameManager.Current.MoveToNextState();
        }
    
        public void PlaceMeeple()
        {
            if (currentMeeple.CheckPlacement())
            {
                //Debug.Log("Can be placed");
                currentMeeple.Place();
            
                vertexIndicator.Disable();
                
                AudioManager.PlaySound("IsPlaced");
                Debug.Log($"{GameManager.Current.CurrentPlayer.Name} placed a seed on {currentMeeple.Vertex.Type}");
            
                GameManager.Current.MoveToNextState();
            }
            else
            {
                AudioManager.PlaySound("Failed");
                Debug.Log("Cannot be placed");
            }
        }

        public void CancelMeeple()
        {
            Destroy(currentMeepleObject);
            currentMeeple = null;
        
            vertexIndicator.Disable();
        
            GameManager.Current.MoveToNextState();
        }

        public void SkipMeeple()
        {
            GameManager.Current.MoveToNextState();
            GameManager.Current.MoveToNextState();
        }
    
        #endregion

        #region Scoring

        
        public void Score()
        {
            for (var i = 0; i < Graphs.Count; i++)
            {
                Graph graph = Graphs[i];
                if (graph.Type == AreaType.Meadow) continue;
                if (graph.IsScored) continue;
                if (!graph.IsComplete) continue;

                graph.Score(false);
                UnityEngine.Debug.Log("Graph " + graph.ID + " of Type " + 
                                      graph.Type.ToString() + " complete " + graph.IsComplete
                                      + " vertice count " + graph.Vertices.Count);
            
                Debug.Log($"{graph.Type} completed!");

                Graphs.RemoveAt(i);

                AudioManager.PlaySound("Score added");
            }
        }

        public void ScoreEndGame()
        {
            foreach(Graph graph in Graphs)
            {
                graph.Score(true);
            }
        }

        #endregion
        
        public void Deselect()
        {
            if (currentMeeple != null)
            {
                currentMeeple.Deselect();
            }

            currentTile.Deselect();
        }
    
        public void PrintGraphs()
        {
            foreach(Graph graph in Graphs)
            {
                Debug.Log("Graph " + graph.ID + " of Type " + 
                          graph.Type.ToString() + " complete " + graph.IsComplete 
                          + " vertice count " + graph.Vertices.Count);
            }
        }
    }
}