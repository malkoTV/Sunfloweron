using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tools;
using UI_Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
    public class SavingManager : MonoBehaviour
    {
        public static SavingManager Instance;
        
        [SerializeField] 
        private List<SaveUI> saveUIs = new List<SaveUI>();

        private void Awake()
        {
            Instance = this;
        }

        public void Initialize()
        {
            for (int i = 0; i < saveUIs.Count; i++)
            {
                SaveData save = SavingSystem.Load(i);
                saveUIs[i].Initialize(i, save);
            }
        }

        public static void CreateNewSave(int idx)
        {
            SaveData save = new SaveData();
            save.ID = idx;

            GameManager.CurrentSave = save;
            GameManager.newGame = true;
            
            var op = SceneManager.LoadSceneAsync("GameplayScene");
        }

        public static void LoadGame(SaveData save)
        {
            GameManager.CurrentSave = save;
            GameManager.newGame = false;
            
            Debug.Log("Begin load.");
            var op = SceneManager.LoadSceneAsync("GameplayScene");
            op.allowSceneActivation = true;
            op.completed += Loaded;
        }

        private static void Loaded(AsyncOperation asyncOperation)
        {
            
        }
    }
}