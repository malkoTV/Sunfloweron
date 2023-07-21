using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gameplay
{
    public class CardDeck
    {
        #region Fields

        private static int cardsTypeCount = 24;
        private static int cardsTotal = 70;
    
        private static readonly GameObject[] TilePrefabs = new GameObject[cardsTypeCount];
        private static readonly Dictionary<int, int> Deck = new Dictionary<int, int>();
        private readonly List<int> fullDeck = new List<int>(cardsTotal);

        #endregion

        public CardDeck()
        {
            fullDeck.Clear();
        
            foreach (var card in Deck)
            {
                for (int i = 0; i < card.Value; i++)
                {
                    fullDeck.Add(card.Key);
                }
            }
        }
        
        #region Properties

        public bool IsEmpty => fullDeck.Count == 0;

        public int CardsLeft => fullDeck.Count;

        #endregion

        #region Methods

        public static void Initialize()
        {
            Deck.Clear();
        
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

            for (int i = 0; i < cardsTypeCount; i++)
            {
                TilePrefabs[i] = (GameObject)Resources.Load(@"Prefabs\" + i);
            }
        }
    
        public void Shuffle()
        {
            System.Random rng = new System.Random(); 
        
            int n = fullDeck.Count;  
            
            while (n > 1) 
            {  
                n--;  
                int k = rng.Next(n + 1);  
                int value = fullDeck[k];  
                fullDeck[k] = fullDeck[n];  
                fullDeck[n] = value;  
            } 
        }

        public GameObject GetTileObj()
        {
            int i = Random.Range(0, fullDeck.Count);
            int tileNum = fullDeck.ElementAt(i);
            fullDeck.RemoveAt(i);

            return TilePrefabs[tileNum];
        }

        public int GetTileIdx()
        {
            int i = Random.Range(0, fullDeck.Count);
            int tileNum = fullDeck.ElementAt(i);

            return tileNum;
        }
    
        public GameObject GetTile(int tileNum)
        {
            fullDeck.Remove(tileNum);
            return TilePrefabs[tileNum];
        }

        public void ReturnTile(int tileNum)
        {
            fullDeck.Add(tileNum);
        }        

        #endregion
    }
}
