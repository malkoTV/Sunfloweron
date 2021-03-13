using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDeck : MonoBehaviour
{
    public static int cardTempCount = 24;
    public static Dictionary<Side, Vertice>[] dicts = new Dictionary<Side, Vertice>[cardTempCount];
    public static Tile[] tileScrObj = new Tile[cardTempCount];
    public static GameObject[] tilePrefabs = new GameObject[cardTempCount];

    public static Dictionary<int, int> deck = new Dictionary<int, int>();

    void Awake()
    {
        //fill the deck
        deck.Add(0, 4);
        deck.Add(1, 2);
        deck.Add(2, 1);
        deck.Add(3, 3);
        deck.Add(4, 1);
        deck.Add(5, 1);
        deck.Add(6, 2);
        deck.Add(7, 3);

        deck.Add(8, 2);
        deck.Add(9, 3);
        deck.Add(10, 2);
        deck.Add(11, 1);
        deck.Add(12, 2);
        deck.Add(13, 2);
        deck.Add(14, 3);
        deck.Add(15, 5);

        deck.Add(16, 3);
        deck.Add(17, 3);
        deck.Add(18, 3);
        deck.Add(19, 3); //start tile is already taken
        deck.Add(20, 8);
        deck.Add(21, 9);
        deck.Add(22, 4);
        deck.Add(23, 1);

        for (int i = 0; i < cardTempCount; i++)
        {
            dicts[i] = new Dictionary<Side, Vertice>();

            tileScrObj[i] = (Tile)Resources.Load(@"Tiles\Tile " + i);
            tilePrefabs[i] = (GameObject)Resources.Load(@"Prefabs\" + i);
        }

        Vertice temp;

        //0 tile (cloister surrounded by fields)
        temp = new Vertice(TileType.field, 4);
        foreach(Side s in TileScript.Sides())
        {
            dicts[0].Add(s, temp);
        }

        //1 tile (cloister surrounded by fields + road to it)
        temp = new Vertice(TileType.field, 5);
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
                
        //9 tile (half city, half field plus road)
        temp = new Vertice(TileType.city, 2);
        dicts[9].Add(Side.top, temp);
        dicts[9].Add(Side.left, temp);
        dicts[9].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field, 2);
        dicts[9].Add(Side.top_right, temp);
        dicts[9].Add(Side.bottom_left, temp);

        temp = new Vertice(TileType.road, 2);
        dicts[9].Add(Side.right, temp);
        dicts[9].Add(Side.bottom, temp);

        dicts[9].Add(Side.bottom_right, new Vertice(TileType.field, 2));

        //10 Tile (same as 9 but eith a shield)
        dicts[10] = dicts[9];

        //11 Tile 
        temp = new Vertice(TileType.city, 2);
        foreach (Side s in TileScript.Sides())
        {
            dicts[11].Add(s, temp);
        }
        dicts[11][Side.top] = new Vertice(TileType.field, 1);
        dicts[11][Side.bottom] = new Vertice(TileType.field, 1);

        //12 Tile (same as 11 but eith a shield)
        dicts[12] = dicts[11];

        //13 Tile
        temp = new Vertice(TileType.field, 2);
        foreach (Side s in TileScript.Sides())
        {
            dicts[13].Add(s, temp);
        }
        temp = new Vertice(TileType.city, 1);
        dicts[13][Side.top] = temp;
        dicts[13][Side.top_left] = temp;
        dicts[13][Side.left] = new Vertice(TileType.city, 1);

        //14 Tile
        temp = new Vertice(TileType.field, 2);
        foreach (Side s in TileScript.Sides())
        {
            dicts[14].Add(s, temp);
        }
        dicts[14][Side.top] = new Vertice(TileType.city, 1);
        dicts[14][Side.bottom] = new Vertice(TileType.city, 1);

        //15 Tile
        temp = new Vertice(TileType.field, 2);
        foreach (Side s in TileScript.Sides())
        {
            dicts[15].Add(s, temp);
        }
        temp = new Vertice(TileType.city);
        dicts[15][Side.top] = temp;
        dicts[15][Side.top_right] = temp;
        dicts[15][Side.top_left] = temp;

        //16 Tile
        temp = new Vertice(TileType.city);
        dicts[16].Add(Side.top, temp);
        dicts[16].Add(Side.top_right, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[16].Add(Side.top_left, temp);
        dicts[16].Add(Side.right, temp);
        dicts[16].Add(Side.bottom_right, temp);

        temp = new Vertice(TileType.road, 2);
        dicts[16].Add(Side.left, temp);
        dicts[16].Add(Side.bottom, temp);

        dicts[16].Add(Side.bottom_left, new Vertice(TileType.field));

        //17 Tile
        temp = new Vertice(TileType.city);
        dicts[17].Add(Side.top, temp);
        dicts[17].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[17].Add(Side.top_right, temp);
        dicts[17].Add(Side.left, temp);
        dicts[17].Add(Side.bottom_left, temp);

        dicts[17].Add(Side.bottom_right, new Vertice(TileType.field, 2));

        temp = new Vertice(TileType.road, 2);
        dicts[17].Add(Side.right, temp);
        dicts[17].Add(Side.bottom, temp);

        //18 Tile
        dicts[18].Add(Side.top, new Vertice(TileType.city));
        dicts[18].Add(Side.right, new Vertice(TileType.road));
        dicts[18].Add(Side.bottom, new Vertice(TileType.road));
        dicts[18].Add(Side.left, new Vertice(TileType.road));

        temp = new Vertice(TileType.field, 2);
        dicts[18].Add(Side.top_right, temp);
        dicts[18].Add(Side.top_left, temp);
        dicts[18].Add(Side.bottom_right, new Vertice(TileType.field, 2));
        dicts[18].Add(Side.bottom_left, new Vertice(TileType.field, 2));

        //19 tile
        dicts[19].Add(Side.top, new Vertice(TileType.city));

        temp = new Vertice(TileType.road, 2);
        dicts[19].Add(Side.right, temp);
        dicts[19].Add(Side.left, temp);

        temp = new Vertice(TileType.field, 2);
        dicts[19].Add(Side.top_right, temp);
        dicts[19].Add(Side.top_left, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[19].Add(Side.bottom_right, temp);
        dicts[19].Add(Side.bottom_left, temp);
        dicts[19].Add(Side.bottom, temp);

        //20 Tile
        temp = new Vertice(TileType.road, 2);
        dicts[20].Add(Side.top, temp);
        dicts[20].Add(Side.bottom, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[20].Add(Side.top_right, temp);
        dicts[20].Add(Side.right, temp);
        dicts[20].Add(Side.bottom_right, temp);

        temp = new Vertice(TileType.field, 3);
        dicts[20].Add(Side.top_left, temp);
        dicts[20].Add(Side.left, temp);
        dicts[20].Add(Side.bottom_left, temp);

        //21 tile
        temp = new Vertice(TileType.field, 4);
        dicts[21].Add(Side.top, temp);
        dicts[21].Add(Side.right, temp);

        dicts[21].Add(Side.top_right, temp);
        dicts[21].Add(Side.top_left, temp);
        dicts[21].Add(Side.bottom_right, temp);
        dicts[21].Add(Side.bottom_left, new Vertice(TileType.field, 2));

        temp = new Vertice(TileType.road, 2);
        dicts[21].Add(Side.bottom, temp);
        dicts[21].Add(Side.left, temp);

        //22 Tile
        temp = new Vertice(TileType.field, 3);
        dicts[22].Add(Side.top, temp);
        dicts[22].Add(Side.top_left, temp);
        dicts[22].Add(Side.top_right, temp);

        dicts[22].Add(Side.bottom_right, new Vertice(TileType.field, 2));
        dicts[22].Add(Side.bottom_left, new Vertice(TileType.field, 2));

        dicts[22].Add(Side.right, new Vertice(TileType.road));
        dicts[22].Add(Side.left, new Vertice(TileType.road));
        dicts[22].Add(Side.bottom, new Vertice(TileType.road));

        //23 Tile
        foreach (Side s in TileScript.MainSides())
        {
            dicts[23].Add(s, new Vertice(TileType.road));
        }
        foreach (Side s in TileScript.SubSides())
        {
            dicts[23].Add(s, new Vertice(TileType.field, 2));
        }
    }
}
