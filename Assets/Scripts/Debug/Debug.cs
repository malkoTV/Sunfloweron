using System;
using System.Collections;
using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;

namespace Carcassonne
{
    public class Debug : MonoBehaviour
    {
        private static Debug current;

        private static Dictionary<AreaType, Color> colors = new Dictionary<AreaType, Color>();
        private static GameObject dotPrefab;

        private void Awake()
        {
            current = this;
            
            dotPrefab = Resources.Load<GameObject>(@"Prefabs\Dot prefab");
            try
            {
                colors.Add(AreaType.Field, Color.yellow);
                colors.Add(AreaType.Road, Color.gray);
                colors.Add(AreaType.Meadow, Color.green);
                colors.Add(AreaType.Yard, Color.red);
            }
            catch
            {
                // ignored
            }
        }

        public GameObject textObjectPrefab;
        
        public static void LogInGame(object toLog, bool fadeOut = true)
        {
            UnityEngine.Debug.Log(toLog);

            current?.LogNotStatic(toLog, fadeOut);
        }        

        public static void Log(object toLog)
        {
            UnityEngine.Debug.Log(toLog);
        }

        public static void ShowError(object toLog)
        {
            UnityEngine.Debug.Log(toLog);
            
            //todo show error popup
        }

        private void LogNotStatic(object toLog, bool fadeOut = true)
        {
            GameObject textObj = Instantiate(current.textObjectPrefab, current.transform);
            textObj.transform.SetAsFirstSibling();
            var myText = textObj.GetComponent<TextMeshProUGUI>();
            myText.text = toLog.ToString();

            if (fadeOut)
            {
                LeanTween.value(myText.gameObject, a => myText.color = a,
                        new Color(1, 1, 1, 1), new Color(1, 1, 1, 0), 3f)
                    .setDelay(2f)
                    .setOnComplete((() => { Destroy(textObj); }));
            }
        }

        public static void DrawLine(Vector3 startPos, Vector3 endPos, Color color, float duration)
        {
            UnityEngine.Debug.DrawLine(startPos, endPos, color, duration);
        }

        public static void DrawVertex(Vertex vertex)
        {
            //todo visualize vertes
        }
        
        public static void DrawEdge(Vertex v1, Vertex v2, float duration)
        {
            //todo visualize edges
            /*
            Vector3 delta = new Vector3(0, 0, 0);
            for (int j = 0; j < 10; j++)
            {
                delta += new Vector3(j / 1000f, j / 1000f, 0);
                Debug.DrawLine(dotIndicator.transform.position + delta, 
                    list[i].dotIndicator.transform.position + delta,
                    colors[Type], 1000f);
            }*/
        }

        /*
        public virtual void InitInstance(Tile tile, GameObject dot)
        {
            dot.transform.GetChild(0).GetComponent<SpriteRenderer>().color = colors[Type];
            dot.GetComponent<Dot>().Initialize(ID);
            //dotIndicator.GetComponent<Dot>().Initialize(MaxEdgeCount);
            this.dotIndicator = dot;
            this.tile = tile;
        
            initialized = true;
        }*/
    }
    
    public class Load : IDisposable 
    {
        //todo loading indicator
        
        public Load(string text) 
        {
            //CanvasUtilities.Instance.Toggle(true, text);
        }

        public void Dispose() 
        {
            //CanvasUtilities.Instance.Toggle(false);
        }
    }
}

