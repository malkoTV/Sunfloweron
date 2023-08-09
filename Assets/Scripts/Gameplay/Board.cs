using System;
using System.Collections.Generic;
using System.Linq;
using Managers;
using Sirenix.Utilities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    public class Board : NetworkBehaviour
    {
        #region Fields

        public bool IsOnline = false;
        
        private static float speed = 15.0f;
        
        //debug
        [Range(0, 23)] public int tileNum;
        
        //vertex indicator
        [FormerlySerializedAs("vertexIndicator")] public VertexTypeIndicator vertexTypeIndicator;
        
        public GameObject baseTilePrefab;
        [FormerlySerializedAs("highlightedTilePrefab")] 
        public GameObject highlightedPositionPrefab;
        public GameObject meeplePrefab;
        
        public List<GameObject> tileObjects = new List<GameObject>();
        public HashSet<Vector3> nextPositions = new HashSet<Vector3>();
        public List<GameObject> highlightedTiles = new List<GameObject>();

        public GameObject currentTileObject;
        public Tile currentTile;
        private GameObject currentMeepleObject;
        public Meeple currentMeeple;

        #endregion

        #region Properties

        public Vector3 GridSize { get; private set; }
        
        public CardDeck Deck { get; set; }

        public List<Graph> Graphs { get; } = new List<Graph>();

        #endregion

        public void Initialize()
        {
            var tileCollider = baseTilePrefab.GetComponent<BoxCollider2D>();
            GridSize = tileCollider.size;
        }

        private void InitFirstTile()
        {
            //init 19 tile 
            GameObject tilePrefab = Deck.GetTile(19);
            Vector3 pos = Vector3.zero;
            GameObject firstTileObj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
            tileObjects.Add(firstTileObj);
        
            Tile firstTile = firstTileObj.GetComponent<Tile>();
            firstTile.InitInstance(19);

            foreach (var vertex in firstTile.vertices.Values.Distinct().ToList())
            {
                vertex.Graph = new Graph(vertex);
                Graphs.Add(vertex.Graph);
            }

            nextPositions.AddRange(firstTile.NextAvailablePositions());
        
            Destroy(firstTile.objectDrag);
            firstTile.Deselect();
        }

        #region Multiplayer

        //Network variables
        private NetworkVariable<TileNetworkData> tileData;
        private NetworkVariable<MeepleNetworkData> meepleData;
        
        public override void OnNetworkSpawn()
        {
            Debug.Log("Board Spawned. Ownership: " + IsOwner);
        }
        
        private void TransmitGameState()
        {
            try
            {
                if(currentTileObject == null) return;
            
                if (!currentTile.Placed)
                {
                    var tileState = new TileNetworkData
                    {
                        Position = currentTileObject.transform.position,
                        //Rotation = currentTileObject.transform.rotation.eulerAngles
                    };
                
                    //check if the player is currently the owner of the board
                    if (IsOwner)
                    {
                        tileData.Value = tileState;
                    }
                    else
                    {
                        TransmitTileState_ServerRpc(tileState);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Log("Tile data transmission failed");
            }

            try
            {
                if(currentMeepleObject == null) return;
                
                if (!currentMeeple.IsPlaced)
                {
                    var meepleState = new MeepleNetworkData
                    {
                        Position = currentMeepleObject.transform.position
                    };
                
                    if (IsOwner)
                    {
                        meepleData.Value = meepleState;
                    }
                    else
                    {
                        TransmitMeepleState_ServerRpc(meepleState);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Log("Meeple data transmission failed");
            }
        }

        [ServerRpc]
        private void TransmitTileState_ServerRpc(TileNetworkData state)
        {
            tileData.Value = state;
        }

        [ServerRpc]
        private void TransmitMeepleState_ServerRpc(MeepleNetworkData state)
        {
            meepleData.Value = state;
        }

        private void ConsumeState()
        {
            try
            {
                //set the tile pos
                if (currentTileObject != null)
                {
                    currentTileObject.transform.position = tileData.Value.Position;
                }

                //set the meeple pos
                if (currentMeepleObject != null)
                {
                    currentMeepleObject.transform.position = meepleData.Value.Position;
                }
            }
            catch (Exception ex)
            {
                Debug.Log("Tile & Meeple data consumption failed");
            }
        }

        #endregion

        #region Unity Methods

        private void Awake()
        {
            var permission = NetworkVariableWritePermission.Owner;
            
            tileData = new NetworkVariable<TileNetworkData>(writePerm: permission);
            meepleData = new NetworkVariable<MeepleNetworkData>(writePerm: permission);
            
            Deck = new CardDeck();
            Deck.Shuffle();

            InitFirstTile();
        }
        
        private void Start()
        {
            vertexTypeIndicator.Disable();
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

            if(!IsOnline) return;
            
            if (IsOwner)
            {
                TransmitGameState();
            }
            else
            {
                ConsumeState();
            }
        }
        
        public override void OnDestroy() 
        {
            base.OnDestroy();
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
            if (IsOnline)
            {
                Debug.Log("In Lobby: " + LobbyManager.InLobby);
                RequestTile_ServerRpc();
            }
            else
            {
                GetTile();
                GameManager.Current.MoveToNextState();
            }
        }

        public void GetTile()
        {
            GameObject tilePrefab = Deck.GetTileObj(); 
            
            Vector3 pos = Camera.main.transform.position;
            pos.z = 0;
            currentTileObject = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
            tileObjects.Add(currentTileObject);
            currentTile = currentTileObject.GetComponent<Tile>();
        
            int idx = Int32.Parse(tilePrefab.name);
            currentTile.InitInstance(idx);
            
            HighlightAvailablePos();

            if (highlightedTiles.Count == 0)
            {
                // rare case when a tile cannot be placed
                RedrawTile();
            }
        }

        private void HighlightAvailablePos()
        {
            List<Vector3> availablePositions = new List<Vector3>();
            
            foreach (var pos in nextPositions)
            {
                if (currentTile.CheckPlacementAt(pos))
                {
                    availablePositions.Add(pos);
                }
            }

            foreach (var pos in availablePositions)
            {
                GameObject highlight = Instantiate(highlightedPositionPrefab, pos, Quaternion.identity, transform);
                highlightedTiles.Add(highlight);
            }
        }

        private void HideAvailablePos()
        {
            foreach (var highlighted in highlightedTiles)
            {
                Destroy(highlighted);
            }
            
            highlightedTiles.Clear();
        }

        public Tile SpawnTile(int tileNum, Vector2 pos)
        {
            //GameObject tilePrefab = Deck.GetTileObj();   
            GameObject tilePrefab = Deck.GetTile(tileNum);
            
            //multiplayer part
            currentTileObject = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
            tileObjects.Add(currentTileObject);
            currentTile = currentTileObject.GetComponent<Tile>();
        
            int idx = Int32.Parse(tilePrefab.name);
            currentTile.InitInstance(idx);
            
            HighlightAvailablePos();

            if (highlightedTiles.Count == 0)
            {
                // rare case when a tile cannot be placed
                RedrawTile();
            }

            return currentTile;
        }

        [ServerRpc]
        private void RequestTile_ServerRpc()
        {
            Debug.Log("FireTile SERVER rpc");
            int idx = Deck.GetTileIdx();
            FireTile_ClientRpc(idx);
            
            GameManager.Current.MoveToNextState();
        }

        [ClientRpc]
        private void FireTile_ClientRpc(int tileNum)
        {
            Debug.Log("FireTile CLIENT rpc");
            SpawnTile(tileNum, Camera.main.transform.position);
        }

        public void RotateTile()
        {
            //todo possible improvement - passing the direction
            
            currentTile.Rotate();
            
            if (IsOnline)
            {
                RotateTile_ServerRpc();
            }
        }
        
        [ServerRpc]
        private void RotateTile_ServerRpc()
        {
            RotateTile_ClientRpc();
        }

        [ClientRpc]
        private void RotateTile_ClientRpc()
        {
            if (!IsOwner)
            {
                currentTile.Rotate();
            }
        }

        public bool PlaceTile()
        {
            //todo may need to prevent cheating - check on the server side
            
            if (currentTile.CheckPlacement())
            {
                if (IsOnline)
                {
                    PlaceTile_ServerRpc();
                }
                else
                {
                    currentTile.Place();
                    HideAvailablePos();
                    
                    AudioManager.PlaySound("IsPlaced");
                    Debug.LogInGame($"{GameManager.Current.CurrentPlayer.Name} placed the tile");
                    
                    GameManager.Current.MoveToNextState();
                }

                return true;
            }
            else
            {
                //show text - tile cannot be placed
                //Print the reasons
                AudioManager.PlaySound("Failed");
                Debug.LogInGame("Cannot be placed!");
                return false;
            }
        }
        
        [ServerRpc]
        private void PlaceTile_ServerRpc()
        {
            PlaceTile_ClientRpc(GameManager.Current.CurrentPlayer.Name);
            GameManager.Current.MoveToNextState();
        }

        [ClientRpc]
        private void PlaceTile_ClientRpc(string playerName)
        {
            currentTile.Place();
            HideAvailablePos();
            AudioManager.PlaySound("IsPlaced");
            Debug.LogInGame($"{playerName} placed the tile");
        }

        public void TossTile()
        {
            if (IsOnline)
            {
                TossTile_ServerRpc();
            }
            else
            {
                Destroy(currentTileObject);
                currentTileObject = null;
                Debug.LogInGame($"{GameManager.Current.CurrentPlayer.Name} tossed the tile");
                GameManager.Current.MoveToNextState();
            }
        }
                
        [ServerRpc]
        private void TossTile_ServerRpc()
        {
            TossTile_ClientRpc(GameManager.Current.CurrentPlayer.Name);
            GameManager.Current.MoveToNextState();
        }

        [ClientRpc]
        private void TossTile_ClientRpc(string playerName)
        {
            Destroy(currentTileObject);
            currentTileObject = null;
            Debug.LogInGame($"{playerName} tossed the tile");
        }
    
        public void RedrawTile()
        {
            if (IsOnline)
            {
                RedrawTile_ServerRpc();
            }
            else
            {
                tileObjects.Remove(currentTileObject);
                Destroy(currentTileObject);
                Deck.ReturnTile(currentTile.Index);
                
                GetTile();
            }
        }

        [ServerRpc]
        private void RedrawTile_ServerRpc()
        {
            int idx = Deck.GetTileIdx();
            RedrawTile_ClientRpc(idx);
        }

        [ClientRpc]
        private void RedrawTile_ClientRpc(int tileNum)
        {
            Destroy(currentTileObject);
            Deck.ReturnTile(currentTile.Index);
            
            SpawnTile(tileNum, Camera.main.transform.position);
        }
    
        #endregion

        #region Meeple Placement

        public void PullMeeple()
        {
            if (IsOnline)
            {
                PullMeeple_ServerRpc();
            }
            else
            {
                currentMeepleObject = Instantiate(meeplePrefab, 
                    currentTileObject.transform.position, Quaternion.identity, transform);
                currentMeeple = currentMeepleObject.GetComponent<Meeple>();

                currentMeeple.InitInstance(GameManager.Current.CurrentPlayer, currentTile);
        
                currentMeeple.SnapToClosest();
        
                GameManager.Current.MoveToNextState();
            }
        }

        public Meeple SpawnMeeple(int playerID, Tile tile, Vector2 position)
        {
            Player player = GameManager.Current.GetPlayerByID((ulong)playerID);
            currentMeepleObject = Instantiate(meeplePrefab, 
                position, Quaternion.identity, transform);
            currentMeeple = currentMeepleObject.GetComponent<Meeple>();

            currentMeeple.InitInstance(player, tile);
        
            return currentMeeple;
        }

        [ServerRpc]
        private void PullMeeple_ServerRpc()
        {
            PullMeeple_ClientRpc(GameManager.Current.currentPayerIndex);
            
            GameManager.Current.MoveToNextState();
        }

        [ClientRpc]
        private void PullMeeple_ClientRpc(int currentPlayerIdx)
        {
            Player currentPlayer = GameManager.Current.Players[currentPlayerIdx];
            
            currentMeepleObject = Instantiate(meeplePrefab, 
                currentTileObject.transform.position, Quaternion.identity, transform);
            currentMeeple = currentMeepleObject.GetComponent<Meeple>();

            currentMeeple.InitInstance(currentPlayer, currentTile);
        
            //currentMeeple.OnMoved();
            currentMeeple.SnapToClosest();
        }

        public void OnMeepleMoved()
        {
            if (IsOnline)
            {
                //notify other clients that the meeple moved (invoked only when dragging ended)
                OnMeepleMoved_ServerRpc();
            }
        }

        [ServerRpc]
        public void OnMeepleMoved_ServerRpc()
        {
            OnMeepleMoved_ClientRpc();
        }

        [ClientRpc]
        public void OnMeepleMoved_ClientRpc()
        {
            if (IsOwner) return;
            
            currentMeeple.UpdateVertexInfo();
        }
    
        public bool PlaceMeeple()
        {
            //todo may need to prevent cheating - check on the server side
            
            if (currentMeeple.CheckPlacement())
            {
                if (IsOnline)
                {
                    PlaceMeeple_ServerRpc();
                }
                else
                {
                    currentMeeple.Place();
            
                    vertexTypeIndicator.Disable();
                
                    AudioManager.PlaySound("IsPlaced");
                    Debug.LogInGame($"{GameManager.Current.CurrentPlayer.Name} placed a seed on {currentMeeple.Vertex.Type}");
            
                    GameManager.Current.MoveToNextState();
                }

                return true;
            }
            else
            {
                AudioManager.PlaySound("Failed");
                Debug.LogInGame("Cannot be placed");
                return false;
            }
        }

        [ServerRpc]
        private void PlaceMeeple_ServerRpc()
        {
            PlaceMeeple_ClientRpc(GameManager.Current.CurrentPlayer.Name);
            
            GameManager.Current.MoveToNextState();
        }

        [ClientRpc]
        private void PlaceMeeple_ClientRpc(string playerName)
        {
            vertexTypeIndicator.Disable();
            
            currentMeeple.Place();
            
            AudioManager.PlaySound("IsPlaced");
            Debug.LogInGame($"{playerName} placed a seed on {currentMeeple.Vertex.Type}");
        }

        public void CancelMeeple()
        {
            if (IsOnline)
            {
                CancelMeeple_ServerRpc();
            }
            else
            {
                Destroy(currentMeepleObject);
                currentMeeple = null;
        
                vertexTypeIndicator.Disable();
        
                GameManager.Current.MoveToNextState();
            }
        }
        
        [ServerRpc]
        private void CancelMeeple_ServerRpc()
        {
            CancelMeeple_ClientRpc();
        }

        [ClientRpc]
        private void CancelMeeple_ClientRpc()
        {
            Destroy(currentMeepleObject);
            currentMeeple = null;
        
            vertexTypeIndicator.Disable();

            GameManager.Current.MoveToNextState();
        }

        public void SkipMeeple()
        {
            if (IsOnline)
            {
                SkipMeeple_ServerRpc();
            }
            else
            {
                GameManager.Current.MoveToNextState();
                GameManager.Current.MoveToNextState();
            }
        }

        [ServerRpc]
        private void SkipMeeple_ServerRpc()
        {
            GameManager.Current.MoveToNextState();
            GameManager.Current.MoveToNextState();
        }
    
        #endregion

        #region Scoring

        public void Score(bool fxEnabled = true)
        {
            foreach (var graph in Graphs)
            {
                if (graph.Type == AreaType.Meadow) continue;
                if (graph.IsScored) continue;
                if (!graph.IsComplete) continue;

                graph.Score(false);
                UnityEngine.Debug.Log("Graph " + graph.ID + " of Type " + 
                                      graph.Type.ToString() + " complete " + graph.IsComplete
                                      + " vertex count " + graph.Vertices.Count);
            
                if (fxEnabled)
                {
                    Debug.LogInGame($"{graph.Type} completed!");
                    AudioManager.PlaySound("Score added");
                }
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
            HideAvailablePos();
            
            nextPositions.Remove(currentTile.transform.position);
            nextPositions.AddRange(currentTile.NextAvailablePositions());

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
                Debug.LogInGame("Graph " + graph.ID + " of Type " + 
                          graph.Type.ToString() + " complete " + graph.IsComplete 
                          + " vertex count " + graph.Vertices.Count);
            }
        }

        public void ShowGraphs()
        {
            foreach (var graph in Graphs)
            {
                graph.Show();
            }
        }

        public void HideGraphs()
        {
            foreach (var graph in Graphs)
            {
                graph.Hide();
            }
        }
    }
}