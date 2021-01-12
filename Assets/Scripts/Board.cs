using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public List<Graph> graphs = new List<Graph>();

    public GameObject[] tileObj;

    public GameObject currentTile;
    TileScript currentTileScript;

    float speed = 15.0f;
    private float gridSize = 1.3f;

    void Start()
    {
        TileScript.board = this;
        Graph.board = this;
        
        currentTileScript = currentTile.GetComponent<TileScript>();

        for (int i = 0; i < 4; i++)
        {
            tileObj[i].GetComponent<TileScript>().Initialize(dicts[i]);
        }

        //init 19 tile with graphs
        //city graph
        tileObj[2].GetComponent<TileScript>().vertices[Side.top].graph = 
            new Graph(tileObj[2].GetComponent<TileScript>().vertices[Side.top]);
        graphs.Add(tileObj[2].GetComponent<TileScript>().vertices[Side.top].graph);

        //field 1 graph
        tileObj[2].GetComponent<TileScript>().vertices[Side.top_left].graph =
            new Graph(tileObj[2].GetComponent<TileScript>().vertices[Side.top_left]);
        graphs.Add(tileObj[2].GetComponent<TileScript>().vertices[Side.top_left].graph);

        //road graph
        tileObj[2].GetComponent<TileScript>().vertices[Side.left].graph =
            new Graph(tileObj[2].GetComponent<TileScript>().vertices[Side.left]);
        graphs.Add(tileObj[2].GetComponent<TileScript>().vertices[Side.left].graph);

        //field 2 graph
        tileObj[2].GetComponent<TileScript>().vertices[Side.bottom].graph =
            new Graph(tileObj[2].GetComponent<TileScript>().vertices[Side.bottom]);
        graphs.Add(tileObj[2].GetComponent<TileScript>().vertices[Side.bottom].graph);
    }

    #region Movement
    void FixedUpdate()
    {
        if (currentTile != null)
        {
            if (currentTileScript.NotPlaced)
            {
                Move(currentTile);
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

    #endregion

    public void PlaceTile()
    {
        if (currentTile != null)
        {
            if (currentTileScript.CheckPlacement())
            {
                Debug.Log("Can be placed");
                currentTileScript.Place();
            }
            else
            {
                //show text - tile cannot be placed
                //Print the reasons
                Debug.Log("Cannot be placed");
            }
        }
    }

    public void Check()
    {
        foreach(Graph graph in graphs)
        {
            Debug.Log("Graph " + graph.type.ToString() + " complete " + graph.isComplete());
        }
    }

    public void Initialize()
    {
        for(int i = 0; i < tileObj.Length; i++)
        {
            tileObj[i].GetComponent<TileScript>().Initialize(dicts[i]);
        }
    }
}
