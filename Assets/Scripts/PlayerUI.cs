using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    private Player player;
    
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI meeplesLeftText;
    public TextMeshProUGUI scoreText;
    public List<Image> meeples;

    public void Initialize(Player player)
    {
        this.player = player;

        icon.color = player.Color;
        nameText.text = player.Name;
        
        for (int i = 0; i < player.MeepleCount; i++)
        {
            meeples[i].color = player.Color;
        }
        
        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = player.Score.ToString();

        for (int i = meeples.Count - 1; i >= player.MeepleCount; i--)
        {
            meeples[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < player.MeepleCount; i++)
        {
            meeples[i].gameObject.SetActive(true);
        }
    }
}
