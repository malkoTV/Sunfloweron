using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public GameObject[] tileObj;
    private Dictionary<Side, Vertice>[] dicts = new Dictionary<Side, Vertice>[3];
  
    private int[] tileIdx = { 18, 21, 19 };

    public GameObject currentTile;
    TileScript currentTileScript;

    float speed = 15.0f;
    private float gridSize = 1.3f;

    void Start()
    {
        Vertice temp;

        for(int i = 0; i < 3; i++)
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
        temp = new Vertice(TileType.field);
        dicts[1].Add(Side.top, temp);
        dicts[1].Add(Side.right, temp);

        dicts[1].Add(Side.top_right, temp);
        dicts[1].Add(Side.top_left, temp);
        dicts[1].Add(Side.bottom_right, temp);
        dicts[1].Add(Side.bottom_left, new Vertice(TileType.field));

        temp = new Vertice(TileType.road);
        dicts[1].Add(Side.bottom, temp);
        dicts[1].Add(Side.left, temp);

        //19 tile
        dicts[2].Add(Side.top, new Vertice(TileType.city));

        temp = new Vertice(TileType.road);
        dicts[2].Add(Side.right, temp);
        dicts[2].Add(Side.left, temp);

        temp = new Vertice(TileType.field);
        dicts[2].Add(Side.top_right, temp);
        dicts[2].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field);
        dicts[2].Add(Side.bottom_right, temp);
        dicts[2].Add(Side.bottom_left, temp);
        dicts[2].Add(Side.bottom, temp);

        currentTileScript = currentTile.GetComponent<TileScript>();

        for (int i = 0; i < 3; i++)
        {
            tileObj[i].GetComponent<TileScript>().Initialize(dicts[i]);
        }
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
            //Print(currentTileScript.IndicatorArray);
            bool canBePlaced = currentTileScript.CheckPlacement();
            if (canBePlaced)
            {
                currentTileCollider.size = colliderSize;
                currentTileScript.PlaceTile();

                currentTile.GetComponent<SpriteRenderer>().sortingOrder = 0;

                UpdateMap();

                //map.Add(currentTile); //not sure if I need it
                RemoveCurrentTile();
            }
            else
            {
                //show text - tile cannot be placed
            }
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
