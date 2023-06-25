using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class GlobalLobbiesUI : MonoBehaviour
{
    [SerializeField] private GameObject lobbyUIPrefab;
    [SerializeField] private Transform lobbyParent;
    [SerializeField] private GameObject noLobbiesText;
    [SerializeField] private float lobbyRefreshRate = 2;
    [SerializeField] public TMP_Dropdown typeDropdown;

    private readonly List<LobbyUI> currentLobbySpawns = new();
    private float nextRefreshTime;

    private void Update()
    {
        if (Time.time >= nextRefreshTime) FetchLobbies();
    }

    private void OnEnable()
    {
        noLobbiesText.SetActive(false);
        foreach (Transform child in lobbyParent) Destroy(child.gameObject);
        currentLobbySpawns.Clear();
        Load.Show_Static(FetchLobbies());
    }

    private async Task FetchLobbies()
    {
        try
        {
            nextRefreshTime = Time.time + lobbyRefreshRate;

            // Grab all current lobbies
            var allLobbies = await LobbyManager.GatherLobbies();

            // Destroy all the current Lobby panels which don't exist anymore.
            // Exclude our own homes as it'll show for a brief moment after closing the room
            var lobbyIds = allLobbies.Where(l => l.HostId != Authentication.PlayerId).Select(l => l.Id);
            var notActive = currentLobbySpawns
                .Where(l => !lobbyIds.Contains(l.Lobby.Id)).ToList();

            foreach (var panel in notActive)
            {
                Destroy(panel.gameObject);
                currentLobbySpawns.Remove(panel);
            }

            // Update or spawn the remaining active lobbies
            foreach (var lobby in allLobbies)
            {
                var current = currentLobbySpawns
                    .FirstOrDefault(p => p.Lobby.Id == lobby.Id);
                
                if (current != null)
                {
                    current.Initialize(lobby);
                }
                else
                {
                    var panel = Instantiate(lobbyUIPrefab, lobbyParent);
                    current = panel.GetComponent<LobbyUI>();
                    current.Initialize(lobby);
                    currentLobbySpawns.Add(current);
                }
            }

            noLobbiesText.SetActive(!currentLobbySpawns.Any());
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "loading_lobbies_failed");
            ConfirmationDialog.InitializeOK_Static(str, null);
        }
    }
}
