using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewLobbyUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Dropdown typeDropdown;
    public TMP_Dropdown playersDropdown;
    public Toggle privateToggle;

    private void Start()
    {
        SetOptions(typeDropdown, Enum.GetNames(typeof(GameType)));
        SetOptions(playersDropdown, new []{"2", "3", "4", "5"});

        void SetOptions(TMP_Dropdown dropdown, IEnumerable<string> values)
        {
            dropdown.options = values.Select(type => 
                new TMP_Dropdown.OptionData {text = type}).ToList();
        }
    }

    private void OnDisable()
    {
        nameInput.text = "";
    }

    public static event Action<LobbyData> LobbyCreated;

    public void OnCreateClicked()
    {
        var lobbyData = new LobbyData
        {
            Name = nameInput.text,
            MaxPlayers = playersDropdown.value + 2,
            Type = (GameType) typeDropdown.value,
            IsPrivate = privateToggle.isOn
        };
        
        LobbyCreated?.Invoke(lobbyData);
    }
}
