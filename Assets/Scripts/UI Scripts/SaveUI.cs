using System;
using Managers;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace UI_Scripts
{
    public class SaveUI : MonoBehaviour
    {
        private int index;
        private SaveData save;

        public TextMeshProUGUI nameText;
        public TextMeshProUGUI dateText;
        public Button deleteButton;


        public void Initialize(int idx, SaveData saveData)
        {
            index = idx;
            save = saveData;
            
            UpdateUI();
        }

        public void UpdateUI()
        {
            if (save != null)
            {
                nameText.text = "Save " + (save.ID + 1);
                dateText.text = save.Date;
                deleteButton.gameObject.SetActive(true);
                
            }
            else
            {
                nameText.text = "Save slot";
                dateText.text = "";
                
                deleteButton.gameObject.SetActive(false);
            }
        }

        public void SaveButton_OnClick()
        {
            if (save != null)
            {
                //if save exists - load it
                SavingManager.LoadGame(save);
            }
            else
            {
                //if save is empty (empty slot) - save to it
                SavingManager.CreateNewSave(index);
            }
        }

        public void DeleteButton_OnClick()
        {
            if (save != null)
            {
                string str = LocalizationSettings.StringDatabase
                    .GetLocalizedString("StringTable",
                        "delete_save");
                ConfirmationDialog.InitializeConfirmation_Static(str, () =>
                {
                    SavingSystem.Delete(save.ID);
                    save = null;
                    UpdateUI();
                }, null);
            }
        }
    }
}