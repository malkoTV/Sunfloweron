using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public struct TileNetworkData : INetworkSerializable
{
    private float x;
    private float y;

    private int rotZ;

    internal Vector3 Position
    {
        get => new Vector3(x, y, 0);
        set
        {
            x = value.x;
            y = value.y;
        }
    }

    internal Vector3 Rotation
    {
        get => new Vector3(0, 0, rotZ);
        set => rotZ = (int) value.z;
    }
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref x);
        serializer.SerializeValue(ref y);
        
        serializer.SerializeValue(ref rotZ);
    }
}
