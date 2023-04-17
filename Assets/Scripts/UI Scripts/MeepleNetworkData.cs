using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public struct MeepleNetworkData : INetworkSerializable
{
    private float x;
    private float y;
    
    internal Vector3 Position
    {
        get => new Vector3(x, y, 0);
        set
        {
            x = value.x;
            y = value.y;
        }
    }
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref x);
        serializer.SerializeValue(ref y);
    }
}
