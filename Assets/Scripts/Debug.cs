using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Carcassonne
{
    public class Debug : MonoBehaviour
    {
        private static Debug current;

        private void Awake()
        {
            current = this;
        }

        public GameObject textObjectPrefab;
        
        public static void Log(object toLog, bool fadeOut = true)
        {
            UnityEngine.Debug.Log(toLog);

            current.LogNotStatic(toLog, fadeOut);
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
    }
}

