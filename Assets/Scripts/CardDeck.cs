using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDeck : MonoBehaviour
{
    private static int cardTempCount = 24;
    public static readonly GameObject[] TilePrefabs = new GameObject[cardTempCount];

    public static readonly Dictionary<int, int> Deck = new Dictionary<int, int>();

    void Awake()
    {
        //fill the deck
        Deck.Add(0, 4);
        Deck.Add(1, 2);
        Deck.Add(2, 1);
        Deck.Add(3, 3);
        Deck.Add(4, 1);
        Deck.Add(5, 1);
        Deck.Add(6, 2);
        Deck.Add(7, 3);

        Deck.Add(8, 2);
        Deck.Add(9, 3);
        Deck.Add(10, 2);
        Deck.Add(11, 1);
        Deck.Add(12, 2);
        Deck.Add(13, 2);
        Deck.Add(14, 3);
        Deck.Add(15, 5);

        Deck.Add(16, 3);
        Deck.Add(17, 3);
        Deck.Add(18, 3);
        Deck.Add(19, 3); //start tile is already taken
        Deck.Add(20, 8);
        Deck.Add(21, 9);
        Deck.Add(22, 4);
        Deck.Add(23, 1);

        for (int i = 0; i < cardTempCount; i++)
        {
            TilePrefabs[i] = (GameObject)Resources.Load(@"Prefabs\" + i + " Variant");
        }
    }
}
