using Sirenix.OdinInspector;
using UnityEngine;

namespace Gameplay
{
    public class Player
    {
        private static ulong idGen = 100;
        
        public ulong ID;
        
        #region Fields

        public readonly PlayerUI PlayerUI;

        #endregion

        public Player(string name, Color color, PlayerUI playerUI)
        {
            ID = idGen;
            idGen++;
            
            MeeplesLeft = 8;
            Name = name;
            Color = color;

            PlayerUI = playerUI;
            PlayerUI.Initialize(this);
        }

        #region Properties

        public Color Color { get; }
        public string Name { get; }
        public int Score { get; private set; }
        public int MeeplesLeft { get; private set; }
    
        public bool HasMeeples => MeeplesLeft > 0;

        #endregion

        #region Methods
        
        public void TakeMeeple()
        {
            if (MeeplesLeft > 0)
            {
                MeeplesLeft--;
                PlayerUI.UpdateUI();
            }
        }

        public void ReturnMeeple()
        {
            MeeplesLeft++;
            PlayerUI.UpdateUI();
        }

        public void AddPoints(int score)
        {
            Score += score;
            PlayerUI.UpdateUI();
        }        

        #endregion
    }
}
