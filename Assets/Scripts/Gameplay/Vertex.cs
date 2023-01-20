using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    [Serializable]
    public class Vertex
    {
        #region Fields
    
        public Graph Graph;
        [HideInInspector] 
        public Tile tile;
    
        public int tempId;
        [SerializeField][ValueDropdown("ValuesFunction")]
        protected AreaType type;
        [Range(1, 5)] [SerializeField][FormerlySerializedAs("edgeCount")]
        protected int maxEdgeCount;

        private static int idGen = 1000;

        private HashSet<Vertex> edges = new HashSet<Vertex>();

        private Meeple meeple;

        #endregion

        #region Constructors
   
        public Vertex() { }

        public Vertex(Vertex other)
        {
            ID = idGen++;
            Type = other.Type;
            MaxEdgeCount = other.MaxEdgeCount;
        }

        #endregion

        #region Properties

        public int ID { get; protected set; }

        public AreaType Type
        {
            get => type;
            protected set => type = value;
        }

        public int MaxEdgeCount
        {
            get => maxEdgeCount;
            protected set => maxEdgeCount = value;
        }

        public bool Initialized { get; protected set; }

        public virtual bool IsComplete => (edges.Count == maxEdgeCount);

        #endregion

        #region Methods
    
        public virtual void InitInstance(Tile tile)
        {
            this.tile = tile;
            Initialized = true;
        }

        public void AddEdge(Vertex other)
        {
            edges.Add(other);
        }

        public void AddMeeple(Meeple meepleToAdd)
        {
            meeple = meepleToAdd;
            Graph.AddMeeple(meepleToAdd);
        }
    
        public void Visualize()
        {
            List<Vertex> connectedVertices = edges.ToList();
        
            for(int i = 0; i < MaxEdgeCount && i < edges.Count; i++)
            {
                Debug.DrawVertex(connectedVertices[i]);
                Debug.DrawEdge(this, connectedVertices[i], 1000f);
            }
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            if (obj is Vertex other)
                return this.ID.CompareTo(other.ID);
            else
                throw new ArgumentException("Object is not a Vertex");
        }

        #endregion

        // Member function that returns an object of Type IList.
        private IList<ValueDropdownItem<AreaType>> ValuesFunction()
        {
            return new ValueDropdownList<AreaType>
            {
                { AreaType.Meadow.ToString(), AreaType.Meadow },
                { AreaType.Field.ToString(), AreaType.Field },
                { AreaType.Road.ToString(), AreaType.Road },
                { AreaType.Yard.ToString(), AreaType.Yard }
            };
        }
    }
}