using System;
using System.Collections;
using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Carcassonne
{
    public class Debug : MonoBehaviour
    {
        private static Debug current;

        private static Dictionary<AreaType, Color> colors = new Dictionary<AreaType, Color>();

        public Transform logContent;
        public GameObject logObjectPrefab; 
        public TextMeshProUGUI simpleText;

        private void Awake()
        {
            current = this;
            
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

        public static TextMeshProUGUI CreateText(object toLog, Vector3 position)
        {
            UnityEngine.Debug.Log("At position " + position + " " + toLog);
            return current.CreateTextNotStatic(toLog, position);
        }

        private void LogNotStatic(object toLog, bool fadeOut = true)
        {
            GameObject textObj = Instantiate(logObjectPrefab, logContent);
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

        private TextMeshProUGUI CreateTextNotStatic(object toLog, Vector3 position)
        {
            Vector3 pos = Camera.main.WorldToScreenPoint(position);
            TextMeshProUGUI textObj = Instantiate(simpleText.gameObject, pos, 
                    Quaternion.identity, transform)
                .GetComponent<TextMeshProUGUI>();
            textObj.text = toLog.ToString();
            return textObj;
        }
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

