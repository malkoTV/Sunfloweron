using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using UnityEngine;

public class LeaderboardsPanelUI : MonoBehaviour
{
    public GameObject leaderboard1;
    public GameObject leaderboard2;
    public LeaderUI leaderPrefab;

    private string leaderboard1Name = "TotalGamesWon";
    private string leaderboard2Name = "TotalScore";

    private int entriesPerPage = 20;
    private int max1 = 10;
    private int max2 = 10;
    private int pageL1 = 0;
    private int pageL2 = 0;

    public void Toggle()
    {
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
            UpdateLeaderboards();
        }
    }

    public void NextPage(GameObject leaderboard)
    {
        if (leaderboard == leaderboard1)
        {
            pageL1++;
            LoadLeaderboard(leaderboard1Name, pageL1 * entriesPerPage, entriesPerPage, leaderboard1);
            if (pageL1 >= max1)
            {
                //disable the button
            }
        }
        else if (leaderboard == leaderboard2)
        {
            pageL2++;
            LoadLeaderboard(leaderboard2Name, pageL2 * entriesPerPage, entriesPerPage, leaderboard2);
            if (pageL2 >= max2)
            {
                //disable the button
            }
        }
    }

    public void PreviousPage(GameObject leaderboard)
    {
        if (leaderboard == leaderboard1)
        {
            pageL1--;
            LoadLeaderboard(leaderboard1Name, pageL1 * entriesPerPage, entriesPerPage, leaderboard1);
            if (pageL1 <= 0)
            {
                //disable the button
            }
        }
        else if (leaderboard == leaderboard2)
        {
            pageL2--;
            LoadLeaderboard(leaderboard2Name, pageL2 * entriesPerPage, entriesPerPage, leaderboard2);
            if (pageL2 <= 0)
            {
                //disable the button
            }
        }
    }

    private async Task UpdateLeaderboards()
    {
        LoadLeaderboard(leaderboard1Name, pageL1 * entriesPerPage, entriesPerPage, leaderboard1);
        LoadLeaderboard(leaderboard2Name, pageL2 * entriesPerPage, entriesPerPage, leaderboard2);
    }

    private async void LoadLeaderboard(string leaderboardID, int start, int count, GameObject leaderboard)
    {
        for (int i = 0; i < leaderboard.transform.childCount; i++)
        {
            Destroy(leaderboard.transform.GetChild(i));
        }
        
        LeaderboardScoresPage scoresResponse = await LeaderboardsService.Instance
            .GetScoresAsync(leaderboardID, new GetScoresOptions(){Offset = start, Limit = count});
        
        foreach (var entry in scoresResponse.Results)
        {
            LeaderUI leaderEntry = Instantiate(leaderPrefab.gameObject, leaderboard.transform)
                .GetComponent<LeaderUI>();
            leaderEntry.Initialize(entry);
        }
    }
}
