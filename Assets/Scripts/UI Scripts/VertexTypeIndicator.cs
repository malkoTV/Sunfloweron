using Sirenix.Utilities;
using TMPro;
using UnityEngine;

public class VertexTypeIndicator : MonoBehaviour
{
    public TextMeshProUGUI vertexIndicatorText;

    public void UpdateVertexText(string text)
    {
        if (text.IsNullOrWhitespace())
        {
            gameObject.SetActive(false);
        }
        else
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            
            vertexIndicatorText.text = text;
        }
    }

    public void Disable()
    {
        gameObject.SetActive(false);
    }
}
