using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDeck : MonoBehaviour
{
    static int cardTempCount = 25;
    public static Dictionary<Side, Vertice>[] dicts = new Dictionary<Side, Vertice>[cardTempCount];
    public static Tile[] tileScrObj = new Tile[cardTempCount];

    void Awake()
    {
        for (int i = 0; i < cardTempCount; i++)
        {
            tileScrObj[i] = (Tile)Resources.Load(@"Tiles\Tile " + i);
        }

        for (int i = 0; i < cardTempCount; i++)
        {
            dicts[i] = new Dictionary<Side, Vertice>();
        }

        Vertice temp;

        //0 tile (cloister surrounded by fields)
        temp = new Vertice(TileType.field, 4);
        foreach(Side s in TileScript.Sides())
        {
            dicts[0].Add(s, temp);
        }

        //1 tile (cloister surrounded by fields + road to it)
        temp = new Vertice(TileType.field, 4);
        foreach (Side s in TileScript.Sides())
        {
            dicts[1].Add(s, temp);
        }
        dicts[1][Side.bottom] = new Vertice(TileType.road);

        //2 tile (only city)
        temp = new Vertice(TileType.city, 4);
        foreach (Side s in TileScript.Sides())
        {
            dicts[2].Add(s, temp);
        }

        //3 tile (city with bottom field)
        temp = new Vertice(TileType.city, 3);
        foreach (Side s in TileScript.Sides())
        {
            dicts[3].Add(s, temp);
        }
        dicts[3][Side.bottom] = new Vertice(TileType.field);

        //4 tile (same as 3 but with a shield)
        dicts[4] = dicts[3];

        //5 tile (city with bottom field and road)temp = new Vertice(TileType.city, 3);
        temp = new Vertice(TileType.city, 3);
        foreach (Side s in TileScript.Sides())
        {
            dicts[5].Add(s, temp);
        }
        dicts[5][Side.bottom_right] = new Vertice(TileType.field);
        dicts[5][Side.bottom_left] = new Vertice(TileType.field);
        dicts[5][Side.bottom] = new Vertice(TileType.road);

        //6 tile (same as 5 but with a shield)
        dicts[6] = dicts[5];

        //7 tile (half city half field)
        temp = new Vertice(TileType.city, 2);
        dicts[7].Add(Side.top, temp);
        dicts[7].Add(Side.left, temp);
        dicts[7].Add(Side.top_right, temp);
        dicts[7].Add(Side.top_left, temp);
        dicts[7].Add(Side.bottom_left, temp);

        temp = new Vertice(TileType.field, 2);
        dicts[7].Add(Side.right, temp);
        dicts[7].Add(Side.bottom, temp);
        dicts[7].Add(Side.bottom_right, temp);

        //8 tile (same as 7 but with a shield)
        dicts[8] = dicts[7];

        /*
        //9 tile (half city, half field plus road)
        temp = new Vertice(TileType.city, 2);
        dicts[9].Add(Side.top, temp);
        dicts[9].Add(Side.left, temp);
        dicts[7].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field, 2);
        dicts[7].Add(Side.top_right, temp);
        dicts[7].Add(Side.bottom_left, temp);

        temp = new Vertice(TileType.road, 2);
        dicts[7].Add(Side.right, temp);
        dicts[7].Add(Side.bottom, temp);

        dicts[7].Add(Side.bottom_right, new Vertice(TileType.field, 2));

        //18 Tile
        dicts[18].Add(Side.top, new Vertice(TileType.city));
        dicts[18].Add(Side.right, new Vertice(TileType.road));
        dicts[18].Add(Side.bottom, new Vertice(TileType.road));
        dicts[18].Add(Side.left, new Vertice(TileType.road));

        dicts[18].Add(Side.top_right, new Vertice(TileType.field));
        dicts[18].Add(Side.top_left, new Vertice(TileType.field));
        temp = new Vertice(TileType.field);
        dicts[18].Add(Side.bottom_right, temp);
        dicts[18].Add(Side.bottom_left, temp);

        //19 tile
        dicts[19].Add(Side.top, new Vertice(TileType.city));

        temp = new Vertice(TileType.road, 2);
        dicts[19].Add(Side.right, temp);
        dicts[19].Add(Side.left, temp);

        temp = new Vertice(TileType.field);
        dicts[19].Add(Side.top_right, temp);
        dicts[19].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[19].Add(Side.bottom_right, temp);
        dicts[19].Add(Side.bottom_left, temp);
        dicts[19].Add(Side.bottom, temp);

        //21 tile
        temp = new Vertice(TileType.field, 5);
        dicts[21].Add(Side.top, temp);
        dicts[21].Add(Side.right, temp);

        dicts[21].Add(Side.top_right, temp);
        dicts[21].Add(Side.top_left, temp);
        dicts[21].Add(Side.bottom_right, temp);
        dicts[21].Add(Side.bottom_left, new Vertice(TileType.field, 2));

        temp = new Vertice(TileType.road, 2);
        dicts[21].Add(Side.bottom, temp);
        dicts[21].Add(Side.left, temp);
        */
    }
}
