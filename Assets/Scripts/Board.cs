using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Board : MonoBehaviour
{
    public List<Graph> graphs = new List<Graph>();

    public GameObject[] tileObj;

    private GameObject currentTile;
    TileScript currentTileScript;

    float speed = 15.0f;
    private float gridSize = 1.3f;

    public static LineRenderer LineRenderer;

    private void Awake()
    {
        LineRenderer = GetComponent<LineRenderer>();
        // set width of the renderer
        LineRenderer.startWidth = 0.1f;
        LineRenderer.endWidth = 0.1f;
        
        Vertice.Initialize();
        TileScript.Init();
    }

    void Start()
    {
        TileScript.board = this;
        Graph.board = this;

        //init 19 tile 
        tileObj[0].GetComponent<TileScript>().Initialize(19);

        //city graph
        tileObj[0].GetComponent<TileScript>().vertices[Side.top].graph = 
            new Graph(tileObj[0].GetComponent<TileScript>().vertices[Side.top]);
        graphs.Add(tileObj[0].GetComponent<TileScript>().vertices[Side.top].graph);

        //field 1 graph
        tileObj[0].GetComponent<TileScript>().vertices[Side.top_left].graph =
            new Graph(tileObj[0].GetComponent<TileScript>().vertices[Side.top_left]);
        graphs.Add(tileObj[0].GetComponent<TileScript>().vertices[Side.top_left].graph);

        //road graph
        tileObj[0].GetComponent<TileScript>().vertices[Side.left].graph =
            new Graph(tileObj[0].GetComponent<TileScript>().vertices[Side.left]);
        graphs.Add(tileObj[0].GetComponent<TileScript>().vertices[Side.left].graph);

        //field 2 graph
        tileObj[0].GetComponent<TileScript>().vertices[Side.bottom].graph =
            new Graph(tileObj[0].GetComponent<TileScript>().vertices[Side.bottom]);
        graphs.Add(tileObj[0].GetComponent<TileScript>().vertices[Side.bottom].graph);
    }

    #region Movement
    void FixedUpdate()
    {
        if (currentTile != null)
        {
            if (currentTileScript.NotPlaced)
            {
                //Move(currentTile);
            }
        }
    }

    void Update()
    {
        if (currentTile != null)
        {
            if (currentTileScript.NotPlaced)
            {
                StepMove(currentTile);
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
            position.y += TileScript.colliderSize.x;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            position.y -= TileScript.colliderSize.x;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            position.x += TileScript.colliderSize.x;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            position.x -= TileScript.colliderSize.x;
        }
        obj.transform.position = position;
    }

    #endregion

    public void PullTile()
    {
        List<int> keyList = new List<int>(CardDeck.deck.Keys);
        System.Random rand = new System.Random();
        int idx = keyList[rand.Next(keyList.Count)];

        KeyValuePair<int, int> pair = CardDeck.deck.ElementAt(idx);
        //Debug.Log("key: " + pair.Key + ", value: " + pair.Value);

        CardDeck.deck[pair.Key]--;
        if(pair.Value == 0)
        {
            CardDeck.deck.Remove(pair.Key);
        }

        currentTile = Instantiate(CardDeck.tilePrefabs[pair.Key]);
        currentTileScript = currentTile.AddComponent<TileScript>();
        currentTileScript.Initialize(pair.Key);
    }

    public void PlaceTile()
    {
        if (currentTile != null)
        {
            if (currentTileScript.CheckPlacement())
            {
                Debug.Log("Can be placed");
                currentTileScript.Place();
                currentTile = null;
                currentTileScript = null;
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
        if (currentTile != null)
        {
            currentTileScript.Rotate();
        }
    }

    public void Check()
    {
        foreach(Graph graph in graphs)
        {
            Debug.Log("Graph " + graph.ID + " of type " + 
                graph.type.ToString() + " complete " + graph.isComplete() 
                + " vertice count " + graph.vertices.Count);
        }
    }

    public void Initialize()
    {
        for(int i = 0; i < tileObj.Length; i++)
        {
            tileObj[i].GetComponent<TileScript>().Initialize(i);
        }
    }
}
