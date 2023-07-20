using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Gameplay;
using Managers;
using UnityEngine;

namespace Tools
{
    [Serializable]
    public class SaveData
    {
        public int ID;
        public string Date;

        public List<string> playerNames;
        private List<TurnData> turns = new List<TurnData>();
        public int lastPlayerID;

        public SaveData()
        {
            
        }

        public void AddTile(Player player, Tile tile)
        {
            turns.Add(new TileData(player, tile));
        }

        public void AddMeeple(Meeple meeple)
        {
            turns.Add(new MeepleData(meeple));
        }

        public void Load(Board board)
        {
            Tile tile = null;
            foreach (var turnData in turns)
            {
                if (turnData is TileData tileData)
                {
                    tile = board.SpawnTile(tileData.TileIdx, tileData.Position);

                    //int rotations = (int)(tileData.Rotation / 90f);
                    int rotations = tileData.Rotation;

                    for (int i = 0; i < rotations; i++)
                    {
                        tile.Rotate();
                    }

                    tile.Place();
                }
                else if (turnData is MeepleData meepleData)
                {
                    if(tile == null) continue;

                    Meeple meeple = board.SpawnMeeple(meepleData.PlayerId, tile, meepleData.Position);
                    meeple.Place();
                    
                    board.Score(false);
                }
                
                board.Deselect();
            }

            board.vertexTypeIndicator.Disable();
        }
        
        [OnDeserialized]
        internal void OnDeserializedMethod(StreamingContext context)
        {
            if (turns == null)
            {
                turns = new List<TurnData>();
            }
        }
    }

    [Serializable]
    public class TurnData
    {
        public int PlayerId;
        
        public TurnData() { }

        public TurnData(int playerId)
        {
            PlayerId = playerId;
        }
    }
    
    [Serializable]
    public class TileData : TurnData
    {
        public int TileIdx;
        public Vector2 Position;
        public int Rotation;
        
        public TileData() { }

        public TileData(Player player, Tile tile)
        {
            PlayerId = (int)player.ID;
            TileIdx = tile.Index;
            Position = tile.transform.position;
            //Rotation = (int)tile.transform.rotation.z;
            //Rotation = (int)Math.Abs(360 - tile.transform.localEulerAngles.z);
            //Rotation = (int)Math.Abs(tile.transform.localRotation.eulerAngles.z);
            Rotation = tile.Rotation;
        }
    }

    [Serializable]
    public class MeepleData : TurnData
    {
        public Vector2 Position;
        
        public MeepleData() { }

        public MeepleData(Meeple meeple)
        {
            PlayerId = (int)meeple.Player.ID;
            Position = meeple.transform.position;
        }
    }
}