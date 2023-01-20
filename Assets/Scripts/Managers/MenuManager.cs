using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Canvas canvas;

    public GameObject rulesPrefab;
    
    public Image gameLogo;
    private Vector3 startPos;

    #region Unity Methods

    private void Awake()
    {
        startPos = gameLogo.transform.localPosition;
        gameLogo.transform.localPosition = startPos + new Vector3(0, 400, 0);
    }

    private void Start()
    {
        AudioManager.PlayMusic("Menu theme");
        LeanTween.moveY(gameLogo.rectTransform, startPos.y, 2f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    #endregion

    #region Button OnClick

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

    #endregion
}
