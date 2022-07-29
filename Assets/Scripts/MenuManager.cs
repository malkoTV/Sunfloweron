using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Canvas canvas;
    
    public Image gameLogo;
    private Vector3 startPos;

    public GameObject rulesPrefab;

    private void Awake()
    {
        startPos = gameLogo.transform.position;
        gameLogo.transform.position = startPos + new Vector3(0, 400, 0);
    }

    private void Start()
    {
        AudioManager.PlayMusic("Menu theme");
        LeanTween.moveY(gameLogo.gameObject, startPos.y, 2f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void PlayButtonOnClick()
    {
        SceneManager.LoadSceneAsync("GameplayScene");
    }

    public void RulesButtonOnCLick()
    {
        GameObject rulesObj = Instantiate(rulesPrefab, canvas.transform);

        var closeButton = rulesObj.transform.Find("Close button");
        
        if (closeButton != null)
        {
            var button = closeButton.GetComponent<Button>();
            button.onClick.AddListener(delegate
            {
                Destroy(rulesObj);
            });
        }
    }
}
