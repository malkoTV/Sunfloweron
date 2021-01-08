using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileScript : MonoBehaviour
{
    //scriptable object

    public int index;
    public bool NotPlaced
    {
        get;
        private set;
    }

    //vertices present on the tiles
    Dictionary<Side, Vertice> vertices = new Dictionary<Side, Vertice>();
    
    void Start()
    {
        NotPlaced = true;
    }

    public void Initialize(Dictionary<Side, Vertice> vertices)
    {
        NotPlaced = true;
        this.vertices = vertices;
    }

    public void Place()
    {

    }
}