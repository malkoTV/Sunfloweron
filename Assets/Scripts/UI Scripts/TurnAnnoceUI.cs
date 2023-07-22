using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TurnAnnoceUI : MonoBehaviour
{
    private static TurnAnnoceUI instance;
    
    public TextMeshProUGUI turnText;
    private Transform turnTextParent;

    private void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
        turnTextParent = turnText.transform.parent;
    }
     
    private IEnumerator Display()
    {
        yield return new WaitForSeconds(1f);
        turnTextParent.gameObject.SetActive(true);
        AudioManager.PlaySound("Turn announcement");
        yield return new WaitForSeconds(1.5f);
        gameObject.SetActive(false);
        turnTextParent.gameObject.SetActive(false);
    }

    private void Show(string textToShow)
    {
        turnText.text = textToShow;
        gameObject.SetActive(true);
        StartCoroutine(Display());
    }

    public static void Show_Static(string textToShow)
    {
        instance.Show(textToShow);
    }
}
