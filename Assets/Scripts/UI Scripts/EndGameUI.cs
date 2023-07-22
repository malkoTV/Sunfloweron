using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gameplay;
using UnityEngine;

public class EndGameUI : MonoBehaviour
{
    public List<PlayerUI> winners;

    private Action onCloseAction;

    public void Initialize(List<Player> players, Action onClose)
    {
        for (int i = 0; i < players.Count; i++)
        {
            winners[i].Initialize(players[i]);
        }

        for (int i = winners.Count - 1; i >= players.Count; i--)
        {
            winners[i].gameObject.SetActive(false);
        }
        
        gameObject.SetActive(true);

        onCloseAction = onClose;
    }
    
    public void Toggle()
    {
        onCloseAction?.Invoke();
    }
}
