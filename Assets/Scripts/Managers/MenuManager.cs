using Managers;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Localization.Settings;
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
    public Image gameLogo;
    private Vector3 startPos;

    public LocaleSelector localeSelector;
    
    #region Unity Methods

    private void Awake()
    {
        localeSelector.LoadLocale();
    }

    private void Start()
    {
        AudioManager.PlayMusic("Menu theme");

        if (!skipIntro)
        {
            skipIntro = true;
            
            startPos = gameLogo.transform.localPosition;
            optionsScreen.SetActive(false);
            logoScreen.SetActive(true);
        
            LogoAnimation();
        }
        else
        {
            PlayButton_OnClick();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "quit_game");
            ConfirmationDialog.InitializeConfirmation_Static(str, Application.Quit, null);
        }
    }

    #endregion

    private void LogoAnimation()
    {
        gameLogo.transform.localPosition = startPos + new Vector3(0, 400, 0);
        LeanTween.moveY(gameLogo.rectTransform, startPos.y, 2f);
    }
    
    #region Button OnClick

    public async void PlayButton_OnClick()
    {
        //todo display a loading slider
        
        await LobbyHelper.Instance.Login();
        
        SavingManager.Instance.Initialize();
        
        logoScreen.SetActive(false);
        optionsScreen.SetActive(true);

        onlineOptionsPanel.SetActive(Authentication.IsSignedIn);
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

    #endregion
}
