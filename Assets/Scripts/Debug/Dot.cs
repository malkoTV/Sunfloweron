using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.UI;

public class Dot : MonoBehaviour
{
    private bool initialized;
    private Text text;
    
    public void Initialize(int id)
    {
        if (!initialized)
        { 
            //todo dot initialization
            //var prefab = GameManager.Current.board.vertexIndicatorTextObj;
            var position = Camera.main.WorldToScreenPoint(transform.position);
            var parent = GameManager.Current.canvas.transform;
            //var textObj = Instantiate(prefab, position, Quaternion.identity, parent);
            //text = textObj.GetComponent<Text>();
            //text.text = id.ToString();

            initialized = true;
        }
        else
        {
            text.transform.position = Camera.main.WorldToScreenPoint(transform.position);
        }
    }
}
