using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocaleSelector : MonoBehaviour
{
    private bool active = false;

    public void LoadLocale()
    {
        int localeID = PlayerPrefs.GetInt("Locale", 0);
        ChangeLocale(localeID);
    }

    public void ChangeLocale(int localeID)
    {
        if (active)
        {
            return;
        }

        StartCoroutine(SetLocale(localeID));
    }

    private IEnumerator SetLocale(int localeID)
    {
        active = true;
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeID];
        PlayerPrefs.SetInt("Locale", localeID);
        active = false;
    }
}
