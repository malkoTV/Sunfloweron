using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using UnityEngine;

public class LeaderboardsPanelUI : MonoBehaviour
{
    public Transform leaderboard1;
    public Transform leaderboard2;
    public LeaderUI leaderPrefab;

    private string leaderboard1Name = "TotalGamesWon";
    private string leaderboard2Name = "TotalScore";

    private int entriesPerPage = 100;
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
            Load.Show_Static(UpdateLeaderboards());
        }
    }

    public void NextPage(Transform leaderboard)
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

    public void PreviousPage(Transform leaderboard)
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
        leaderboard1.gameObject.SetActive(false);
        leaderboard2.gameObject.SetActive(false);
        
        await LoadLeaderboard(leaderboard1Name, pageL1 * entriesPerPage, entriesPerPage, leaderboard1);
        await LoadLeaderboard(leaderboard2Name, pageL2 * entriesPerPage, entriesPerPage, leaderboard2);
        
        leaderboard1.gameObject.SetActive(true);
        leaderboard2.gameObject.SetActive(true);
    }

    private async Task LoadLeaderboard(string leaderboardID, int start, int count, Transform leaderboard)
    {
        for (int i = 0; i < leaderboard.childCount; i++)
        {
            Destroy(leaderboard.GetChild(i).gameObject);
        }
        
        LeaderboardScoresPage scoresResponse = await LeaderboardsService.Instance
            .GetScoresAsync(leaderboardID, new GetScoresOptions(){Offset = start, Limit = count});
        
        foreach (var entry in scoresResponse.Results)
        {
            LeaderUI leaderEntry = Instantiate(leaderPrefab.gameObject, leaderboard)
                .GetComponent<LeaderUI>();
            leaderEntry.Initialize(entry);
        }
    }
}
