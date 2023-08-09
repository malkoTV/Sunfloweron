using System;
using System.Collections.Generic;
using System.Linq;
using Managers;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = Carcassonne.Debug;

namespace Gameplay
{
    public class Vertex : MonoBehaviour
    {
        #region Fields

        public Graph Graph;
        [HideInInspector] 
        public Tile tile;
        public SpriteRenderer sr;
        public SpriteRenderer background;
        public SpriteRenderer outline;
        
        // visualization
        public LineRenderer linePrefab;
        public SerializableDictionary<AreaType, Material> areaTypesMaterials;
        //public Collider2D collider2D;
        private TextMeshProUGUI edgesText;
    
        //public int tempId;
        [SerializeField][ValueDropdown("ValuesFunction")]
        protected AreaType type;
        [Range(1, 5)] [SerializeField][FormerlySerializedAs("edgeCount")]
        protected int maxEdgeCount;

        private static int idGen = 1000;

        private HashSet<Vertex> edges = new HashSet<Vertex>();
        private List<LineRenderer> edgesLines = new List<LineRenderer>();

        private Meeple meeple;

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

        public int EdgesLeft => maxEdgeCount - edges.Count;

        public bool Initialized { get; protected set; }

        public virtual bool IsComplete => (edges.Count == maxEdgeCount);

        #endregion

        #region Unity Methods

        private void Awake()
        {
            ID = idGen++;
        }

        private void Start()
        {
            //Visualize();
            outline.gameObject.SetActive(false);
        }

        private void OnMouseEnter()
        {
            Graph.Select();
        }

        private void OnMouseExit()
        {
            Graph.Deselect();
        }

        private void OnMouseUpAsButton()
        {
            //edgesText.text = edges.Count + "/" + maxEdgeCount;
            edgesText.text = Graph.ID.ToString();
            
            edgesText.transform.position = Camera.main.WorldToScreenPoint(transform.position);
            edgesText.gameObject.SetActive(true);
        }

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
            //Visualize();
        }

        public void AddMeeple(Meeple meepleToAdd)
        {
            meeple = meepleToAdd;
            Graph.AddMeeple(meepleToAdd);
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

        #region Visualization

        public void Visualize()
        {
            #if UNITY_EDITOR

            if (edgesText == null)
            {
                edgesText = Debug.CreateText(EdgesLeft, transform.position);
                edgesText.gameObject.SetActive(false);
            }

            if(edgesLines.Count == edges.Count) return;
            foreach (var other in edges)
            {
                VisualizeEdge(other);
            }
            
            #endif
        }

        private void VisualizeEdge(Vertex other)
        {
            LineRenderer lr = Instantiate(linePrefab.gameObject, transform)
                .GetComponent<LineRenderer>();

            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, other.transform.position);
            
            lr.material = areaTypesMaterials[type];
            edgesLines.Add(lr);
            
            lr.gameObject.SetActive(false);
        }

        public void ShowAvailable()
        {
            sr.color = Graph.IsTaken ? Color.red : Color.green;
            gameObject.SetActive(true);
        }

        public void HideAvailable()
        {
            gameObject.SetActive(false);
            background.gameObject.SetActive(false);
            sr.color = areaTypesMaterials[Type].color;
            Destroy(background.gameObject);
        }
        
        public void Show()
        {
            Visualize();
            
            gameObject.SetActive(true);
            int layerTiles = LayerMask.NameToLayer("Tiles");
            gameObject.layer = layerTiles;
            foreach (var line in edgesLines)
            {
                line.gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            int layerIgnoreRaycast = LayerMask.NameToLayer("Ignore Raycast");
            gameObject.layer = layerIgnoreRaycast;
            foreach (var line in edgesLines)
            {
                line.gameObject.SetActive(false);
            }
        }

        public void Select()
        {
            if(background != null)
            {
                //showing available vertices
                sr.color = areaTypesMaterials[Type].color;
                background.gameObject.SetActive(false);
            }
            
            outline.gameObject.SetActive(true);
            outline.sortingLayerName = "Outline";
            sr.sortingLayerName = "Outline";
        }

        public void Deselect()
        {
            if(background != null)
            {
                //showing available vertices
                sr.color = Graph.IsTaken ? Color.red : Color.green;
                background.gameObject.SetActive(true);
            }
            
            outline.gameObject.SetActive(false);
            outline.sortingLayerName = "Meeples";
            sr.sortingLayerName = "Meeples";

            try
            {
                edgesText.gameObject.SetActive(false);
            } catch { }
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