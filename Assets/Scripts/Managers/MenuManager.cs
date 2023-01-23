using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using ParrelSync;
#endif

public class MenuManager : MonoBehaviour
{
    public Canvas canvas;

    public GameObject rulesPrefab;

    public GameObject logoScreen;
    public GameObject optionsScreen;

    public GameObject onlineOptionsPanel;

    public Image gameLogo;
    private Vector3 startPos;

    #region Unity Methods

    private void Awake()
    {
        startPos = gameLogo.transform.localPosition;
    }

    private async void Start()
    {
        AudioManager.PlayMusic("Menu theme");

        optionsScreen.SetActive(false);
        logoScreen.SetActive(true);
        
        LogoAnimation();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    #endregion
    
    private async Task Login()
    {
        string serviceProfileName = "player";
#if UNITY_EDITOR
        serviceProfileName = $"{serviceProfileName}_{ClonesManager.GetCurrentProject().name}";
#endif
        await Authentication.Authenticate(serviceProfileName);
        Debug.Log("Player ID " + Authentication.PlayerId);
    }

    private void LogoAnimation()
    {
        gameLogo.transform.localPosition = startPos + new Vector3(0, 400, 0);
        LeanTween.moveY(gameLogo.rectTransform, startPos.y, 2f);
    }

    private void LoadGame(string saveData)
    {
        SceneManager.LoadSceneAsync("GameplayScene");
    }
    
    #region Button OnClick

    public async void PlayButton_OnClick()
    {
        //Login
        await Login();
        
        logoScreen.SetActive(false);
        optionsScreen.SetActive(true);

        if (Authentication.IsSignedIn)
        {
            onlineOptionsPanel.SetActive(true);
        }
        else
        {
            onlineOptionsPanel.SetActive(false);
        }
    }

    public void BackButton_OnClick()
    {
        optionsScreen.SetActive(false);
        logoScreen.SetActive(true);
        
        LogoAnimation();
    }

    public void RulesButton_OnCLick()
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

    public void SaveSlotOne()
    {
        LoadGame("");
    }

    public void SaveSlotTwo()
    {
        LoadGame("");
    }

    public void SaveSlotThree()
    {
        LoadGame("");
    }

    public void LobbyButton_OnClick()
    {
        
    }

    public void LinkButton_OnClick()
    {
        
    }

    public void CreateButton_OnClick()
    {
        
    }

    #endregion
}
