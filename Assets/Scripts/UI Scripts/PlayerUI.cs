using System.Collections;
using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    private Player player;

    public Sprite highlighted;
    public Sprite regular;

    public Image background;
    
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
        
        for (int i = 0; i < player.MeeplesLeft && i < meeples.Count; i++)
        {
            meeples[i].color = player.Color;
        }
        
        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = player.Score.ToString();

        for (int i = meeples.Count - 1; i >= player.MeeplesLeft && i >= 0; i--)
        {
            meeples[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < player.MeeplesLeft && i < meeples.Count; i++)
        {
            meeples[i].gameObject.SetActive(true);
        }
    }

    public void Select()
    {
        background.sprite = highlighted;
    }

    public void Deselect()
    {
        background.sprite = regular;
    }
}
