using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmationDialog : MonoBehaviour
{
    private static ConfirmationDialog instance;
    
    public TextMeshProUGUI titleText;
    public Button okButton;
    public Button yesButton;
    public Button noButton;

    private Action onOkAction;
    private Action onYesAction;
    private Action onNoAction;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            Hide();
        }
        else
        {
            Destroy(this);
        }
    }

    private void InitializeOK(string text, Action onOkClicked)
    {
        titleText.text = text;
        onOkAction = onOkClicked;
        okButton.gameObject.SetActive(true);
    }

    private void InitializeConfirmation(string text, Action onYesClicked, Action onNoClicked)
    {
        titleText.text = text;
        onYesAction = onYesClicked;
        onNoAction = onNoClicked;
        yesButton.gameObject.SetActive(true);
        noButton.gameObject.SetActive(true);
    }

    public void OK_Clicked()
    {
        onOkAction?.Invoke();
        Hide();
    }

    public void Yes_Clicked()
    {
        onYesAction?.Invoke();
        Hide();
    }

    public void No_Clicked()
    {
        onNoAction?.Invoke();
        Hide();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
        
        okButton.gameObject.SetActive(false);
        yesButton.gameObject.SetActive(false);
        noButton.gameObject.SetActive(false);
    }

    public static void InitializeOK_Static(string text, Action onOkClicked = null)
    {
        instance.InitializeOK(text, onOkClicked);
        instance.Show();
    }

    public static void InitializeConfirmation_Static(string text, Action onYesClicked, Action onNoClicked = null)
    {
        instance.InitializeConfirmation(text, onYesClicked, onNoClicked);
        instance.Show();
    }
}
