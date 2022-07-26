using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Board : MonoBehaviour
{
    public static Board current;
    public Canvas canvas;
    public GameObject textPrefab;
    [Range(0, 23)] public int tileNum;
    
    public List<Graph> graphs = new List<Graph>();

    public GameObject[] tileObj;

    [SerializeField] private Button completenessButton;
    [SerializeField] private Button pullTileButton;
    [SerializeField] private Button rotateButton;
    [SerializeField] private Button placeButton;

    private GameObject currentTileObject;
    Tile _currentTile;

    float speed = 15.0f;
    private float gridSize = 1.3f;

    private void Awake()
    {
        current = this;
        Vertex.Initialize();
        Tile.Initialize();
    }

    void Start()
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
        
        completenessButton.interactable = true;
        pullTileButton.interactable = true;

        rotateButton.interactable = false;
        placeButton.interactable = false;
    }

    #region Movement
    void FixedUpdate()
    {
        if (currentTileObject != null)
        {
            if (_currentTile.NotPlaced)
            {
                //Move(currentTile);
            }
        }
    }

    void Update()
    {
        if (currentTileObject != null)
        {
            if (_currentTile.NotPlaced)
            {
                StepMove(currentTileObject);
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
    
    public void StepMove(GameObject obj)
    {
        Vector3 position = obj.transform.position;
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            position.y += Tile.colliderSize.x;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            position.y -= Tile.colliderSize.x;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            position.x += Tile.colliderSize.x;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            position.x -= Tile.colliderSize.x;
        }
        obj.transform.position = position;
    }

    #endregion

    public void PullTile()
    {
        List<int> keyList = new List<int>(CardDeck.Deck.Keys);
        System.Random rand = new System.Random();
        int idx = keyList[rand.Next(keyList.Count)];

        KeyValuePair<int, int> pair = CardDeck.Deck.ElementAt(idx);

        CardDeck.Deck[pair.Key]--;
        if(pair.Value == 0)
        {
            CardDeck.Deck.Remove(pair.Key);
        }

        currentTileObject = Instantiate(CardDeck.TilePrefabs[pair.Key]);
        //currentTileObject = Instantiate(CardDeck.TilePrefabs[tileNum]);
        _currentTile = currentTileObject.GetComponent<Tile>();

        completenessButton.interactable = false;
        pullTileButton.interactable = false;
        
        rotateButton.interactable = true;
        placeButton.interactable = true;
    }

    public void PlaceTile()
    {
        if (currentTileObject != null)
        {
            if (_currentTile.CheckPlacement())
            {
                Debug.Log("Can be placed");
                _currentTile.Place();
                currentTileObject = null;
                _currentTile = null;
                
                completenessButton.interactable = true;
                pullTileButton.interactable = true;

                rotateButton.interactable = false;
                placeButton.interactable = false;
            }
            else
            {
                //show text - tile cannot be placed
                //Print the reasons
                Debug.Log("Cannot be placed");
            }
        }
    }

    public void RotateTile()
    {
        if (currentTileObject != null)
        {
            _currentTile.Rotate();
        }
    }

    public void Check()
    {
        foreach(Graph graph in graphs)
        {
            Debug.Log("Graph " + graph.ID + " of type " + 
                graph.type.ToString() + " complete " + graph.IsComplete() 
                + " vertice count " + graph.vertices.Count);
        }
    }
}
