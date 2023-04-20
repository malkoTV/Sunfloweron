using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using Unity.Services.Leaderboards.Models;
using UnityEngine;

public class LeaderUI : MonoBehaviour
{
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI scoreText;
    
    public void Initialize(LeaderboardEntry leaderboardEntry)
    {
        rankText.text = (leaderboardEntry.Rank + 1).ToString();
        nameText.text = leaderboardEntry.PlayerName;
        scoreText.text = leaderboardEntry.Score.ToString();
    }
}
