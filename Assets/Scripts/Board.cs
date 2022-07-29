using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Debug = Carcassonne.Debug;

public class Board : MonoBehaviour
{
    public GameObject textPrefab;
    [Range(0, 23)] public int tileNum;

    public CardDeck cardDeck;
    
    public List<Graph> graphs = new List<Graph>();

    public GameObject meeplePrefab;
    public GameObject[] tileObj;

    private GameObject currentTileObject;
    private Tile _currentTile;
    private GameObject currentMeepleObject;
    private Meeple _currentMeeple;
    
    float speed = 15.0f;
    public Vector3 gridSize { get; private set; }

    public void Initialize()
    {
        var tileCollider = tileObj[0].GetComponent<BoxCollider2D>();
        gridSize = tileCollider.size;
    }
    
    private void Awake()
    {
        cardDeck = new CardDeck();
        cardDeck.Shuffle();
    }

    private void Start()
    {
        //init 19 tile 
        
        //city graph
        tileObj[0].GetComponent<Tile>().vertices[Side.top].graph = 
            new Graph(tileObj[0].GetComponent<Tile>().vertices[Side.top]);
        graphs.Add(tileObj[0].GetComponent<Tile>().vertices[Side.top].graph);

        //field 1 graph
        tileObj[0].GetComponent<Tile>().vertices[Side.top_left].graph =
            new Graph(tileObj[0].GetComponent<Tile>().vertices[Side.top_left]);
        graphs.Add(tileObj[0].GetComponent<Tile>().vertices[Side.top_left].graph);

        //road graph
        tileObj[0].GetComponent<Tile>().vertices[Side.left].graph =
            new Graph(tileObj[0].GetComponent<Tile>().vertices[Side.left]);
        graphs.Add(tileObj[0].GetComponent<Tile>().vertices[Side.left].graph);

        //field 2 graph
        tileObj[0].GetComponent<Tile>().vertices[Side.bottom].graph =
            new Graph(tileObj[0].GetComponent<Tile>().vertices[Side.bottom]);
        graphs.Add(tileObj[0].GetComponent<Tile>().vertices[Side.bottom].graph);
    }

    #region Movement

    void Update()
    {
        if (_currentTile != null)
        {
            if (!_currentTile.Placed)
            {
                StepMove(currentTileObject, gridSize);
            }
        }

        if (_currentMeeple != null)
        {
            if (!_currentMeeple.Placed)
            {
                StepMove(currentMeepleObject, gridSize / 2f);
            }
        }
    }

    public void Move(GameObject obj)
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
        GameObject tilePrefab = cardDeck.GetTile();   
        //GameObject tilePrefab = cardDeck.GetTile(tileNum);
        Vector3 pos = (Vector2) Camera.main.transform.position;
        currentTileObject = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
        _currentTile = currentTileObject.GetComponent<Tile>();
        
        int idx = Int32.Parse(tilePrefab.name);
        _currentTile.InitInstance(idx);
        
        GameManager.current.MoveToNextState();
    }

    public void RotateTile()
    {
        _currentTile.Rotate();
    }

    public void PlaceTile()
    {
        if (_currentTile.CheckPlacement())
        {
            //Debug.Log("Can be placed");
            _currentTile.Place();
            
            AudioManager.PlaySound("Placed");
            
            GameManager.current.MoveToNextState();
        }
        else
        {
            //show text - tile cannot be placed
            //Print the reasons
            AudioManager.PlaySound("Failed");
            Debug.Log("Cannot be placed!");
        }
    }

    public void RedrawTile()
    {
        Destroy(currentTileObject);
        cardDeck.ReturnTile(_currentTile.Index);
        
        currentTileObject = Instantiate(cardDeck.GetTile(), transform);
        _currentTile = currentTileObject.GetComponent<Tile>();
    }
    
    #endregion

    #region Meeple Placement

    public void PullMeeple()
    {
        currentMeepleObject = Instantiate(meeplePrefab, 
            currentTileObject.transform.position, Quaternion.identity, transform);
        _currentMeeple = currentMeepleObject.GetComponent<Meeple>();

        _currentMeeple.InitInstance(GameManager.current.currentPlayer, _currentTile);
        
        GameManager.current.MoveToNextState();
    }
    
    public void PlaceMeeple()
    {
        if (_currentMeeple.CheckPlacement())
        {
            //Debug.Log("Can be placed");
            _currentMeeple.Place();
            
            AudioManager.PlaySound("Placed");
            
            GameManager.current.MoveToNextState();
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
        _currentMeeple = null;
        
        GameManager.current.MoveToNextState();
    }

    public void SkipMeeple()
    {
        GameManager.current.MoveToNextState();
        GameManager.current.MoveToNextState();
    }
    
    #endregion
    
    public void Check()
    {
        foreach(Graph graph in graphs)
        {
            Debug.Log("Graph " + graph.ID + " of type " + 
                graph.type.ToString() + " complete " + graph.IsComplete() 
                + " vertice count " + graph.vertices.Count);
        }
    }

    public void Score()
    {
        foreach(Graph graph in graphs)
        {
            if (graph.type == TileType.field) continue;
            if (graph.IsScored) continue;
            if (!graph.IsComplete()) continue;

            graph.Score(false);
            AudioManager.PlaySound("Score added");
        }
    }

    public void ScoreEndGame()
    {
        foreach(Graph graph in graphs)
        {
            if (graph.IsScored) continue;

            graph.Score(true);
        }
    }
}