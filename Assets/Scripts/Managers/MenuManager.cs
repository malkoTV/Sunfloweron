using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Managers;
using Unity.Netcode;
using Unity.Services.Friends;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.SmartFormat.Extensions;
using UnityEngine.SceneManagement;
using Debug = Carcassonne.Debug;
#if UNITY_EDITOR
using ParrelSync;
#endif

public class MenuManager : MonoBehaviour
{
    private static bool skipIntro;
    
    public Canvas canvas;
    public GameObject rulesPrefab;
    public GameObject logoScreen;
    public GameObject optionsScreen;
    public GameObject onlineOptionsPanel;
    public NetworkManager networkManagerPrefab;
    public Image gameLogo;
    private Vector3 startPos;

    public LocaleSelector localeSelector;
    
    private async Task InitializeAsync(IProgress<int> progress)
    {
        int index = 0;
        
        localeSelector.LoadLocale();
        index += 10;
        progress?.Report(index);

        try
        {
            await LobbyHelper.Instance.Login();
            await LobbyHelper.Instance.AwaitLocalUserInitialization();
        }
        catch (Exception ex)
        {
            Debug.LogError("Error signing in");
        }

        index += 50;
        progress?.Report(index);

        try
        {
            await FriendsService.Instance.InitializeAsync();
            await SubscribeToInvites();

        }
        catch (Exception ex)
        {
            Debug.LogError("Initializing Friends service");
        }

        index += 10;
        progress?.Report(index);

        if (NetworkManager.Singleton == null)
        {
            Instantiate(networkManagerPrefab.gameObject);
        }

        index += 20;
        progress?.Report(index);
        
        SavingManager.Instance.Initialize();
        
        index += 10;
        progress?.Report(index);
        
        logoScreen.SetActive(false);
        optionsScreen.SetActive(true);
        onlineOptionsPanel.SetActive(Authentication.IsSignedIn);

        index = 100;
        progress?.Report(index);
    }
    
    #region Unity Methods

    private async void Start()
    {
        #if UNITY_WEBGL
        GameManager.newGame = true;
        var op = SceneManager.LoadSceneAsync("GameplayScene");
        LoadingScreen.Show_Static(op);
        return;
        #endif
        
        AudioManager.PlayMusic("Menu theme");
        
        //loading everything
        var progressIndicator = new Progress<int>();
        LoadingScreen.Show_Static(progressIndicator);
        await InitializeAsync(progressIndicator);
    }

    private void Update()
    {
        #if !UNITY_WEBGL
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitGame();
        }
        #endif
    }

    #endregion

    private void LogoAnimation()
    {
        gameLogo.transform.localPosition = startPos + new Vector3(0, 400, 0);
        LeanTween.moveY(gameLogo.rectTransform, startPos.y, 2f);
    }

    private void ExitGame()
    {
        string str = LocalizationSettings.StringDatabase
            .GetLocalizedString("StringTable",
                "quit_game");
        ConfirmationDialog.InitializeConfirmation_Static(str, Application.Quit, null);
    }

    private async Task SubscribeToInvites()
    {
        FriendsService.Instance.MessageReceived += (e) =>
        {
            // MyCustomMessage must match the same type that was used to send the message to avoid deserialization errors.
            Invite receivedMessage = e.GetMessageAs<Invite>(); 
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "invite_received", 
                    new List<object>(){receivedMessage.PlayerName});
            ConfirmationDialog.InitializeConfirmation_Static(str,
                delegate
                {
                    //joining the lobby
                    LobbyHelper.Instance.JoinLobby(receivedMessage.Code);
                }
            );
        };
    }
    
    #region Button OnClick

    public async void PlayButton_OnClick()
    {
        //todo display a loading slider
        
        /*
        await LobbyHelper.Instance.Login();
        
        SavingManager.Instance.Initialize();
        
        logoScreen.SetActive(false);
        optionsScreen.SetActive(true);

        onlineOptionsPanel.SetActive(Authentication.IsSignedIn);*/
    }

    public void BackButton_OnClick()
    {
        /*
        optionsScreen.SetActive(false);
        logoScreen.SetActive(true);
        
        LogoAnimation();*/
        ExitGame();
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

    #endregion
}
