using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public List<Graph> graphs = new List<Graph>();

    public GameObject[] tileObj;
    private Dictionary<Side, Vertice>[] dicts = new Dictionary<Side, Vertice>[3];
  
    private int[] tileIdx = { 18, 21, 19 };

    public GameObject currentTile;
    TileScript currentTileScript;

    float speed = 15.0f;
    private float gridSize = 1.3f;

    void Start()
    {
        TileScript.board = this;
        Vertice temp;

        for(int i = 0; i < 4; i++)
        {
            dicts[i] = new Dictionary<Side, Vertice>();
        }

        //18 Tile
        dicts[0].Add(Side.top, new Vertice(TileType.city));
        dicts[0].Add(Side.right, new Vertice(TileType.road));
        dicts[0].Add(Side.bottom, new Vertice(TileType.road));
        dicts[0].Add(Side.left, new Vertice(TileType.road));

        dicts[0].Add(Side.top_right, new Vertice(TileType.field));
        dicts[0].Add(Side.top_left, new Vertice(TileType.field));
        temp = new Vertice(TileType.field);
        dicts[0].Add(Side.bottom_right, temp);
        dicts[0].Add(Side.bottom_left, temp);

        //21 tile
        temp = new Vertice(TileType.field, 5);
        dicts[1].Add(Side.top, temp);
        dicts[1].Add(Side.right, temp);

        dicts[1].Add(Side.top_right, temp);
        dicts[1].Add(Side.top_left, temp);
        dicts[1].Add(Side.bottom_right, temp);
        dicts[1].Add(Side.bottom_left, new Vertice(TileType.field, 2));

        temp = new Vertice(TileType.road, 2);
        dicts[1].Add(Side.bottom, temp);
        dicts[1].Add(Side.left, temp);

        //19 tile
        dicts[2].Add(Side.top, new Vertice(TileType.city));

        temp = new Vertice(TileType.road, 2);
        dicts[2].Add(Side.right, temp);
        dicts[2].Add(Side.left, temp);

        temp = new Vertice(TileType.field);
        dicts[2].Add(Side.top_right, temp);
        dicts[2].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[2].Add(Side.bottom_right, temp);
        dicts[2].Add(Side.bottom_left, temp);
        dicts[2].Add(Side.bottom, temp);

        //14 tile


        currentTileScript = currentTile.GetComponent<TileScript>();

        for (int i = 0; i < 4; i++)
        {
            tileObj[i].GetComponent<TileScript>().Initialize(dicts[i]);
        }

        //init 19 tile with graphs
        /*Vertice[] vert = tileObj[2].GetComponent<TileScript>().vertices.Values;
        for (int i = 0; i < vert.Lenght; i++)
        {
            vert[i].graph = new Graph(vert[i]);
            graphs.Add(vert[i].graph);
        }*/

        /*Side[] keys = tileObj[2].GetComponent<TileScript>().vertices.keys;
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i].
        }*/

        /*Graph t = new Graph();
        graphs.Add(t);*/

        tileObj[2].GetComponent<TileScript>().vertices[Side.top].graph = 
            new Graph(tileObj[2].GetComponent<TileScript>().vertices[Side.top]);
        graphs.Add(tileObj[2].GetComponent<TileScript>().vertices[Side.top].graph);

        tileObj[2].GetComponent<TileScript>().vertices[Side.left].graph =
            new Graph(tileObj[2].GetComponent<TileScript>().vertices[Side.left]);
        graphs.Add(tileObj[2].GetComponent<TileScript>().vertices[Side.left].graph);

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
