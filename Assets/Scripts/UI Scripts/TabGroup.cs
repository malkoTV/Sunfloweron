using System;
using System.Collections.Generic;
using UnityEngine;

public class TabGroup : MonoBehaviour
{
    public List<TabButton> tabButtons = new List<TabButton>();
    public List<GameObject> objectsToSwap = new List<GameObject>();

    public TabAnimationType tabAnimation;
    
    public enum TabAnimationType
    {
        SwapSprites,
        Shrink,
        ColorChange
    }
    
    [NonSerialized]
    public TabButton selectedTab;

    [Header("Sprite swapping")]
    public Sprite tabIdle;
    public Sprite tabHover;
    public Sprite tabActive;

    [Header("Shrink sizes")] 
    [Range(0, 1)] public float idleSize = 0.8f;
    [Range(0, 1)] public float hoverSize = 0.9f;
    [Range(0, 1)] public float activeSize = 1.0f;

    [Header("Colors")] 
    public Color idleColor;
    public Color hoverColor;
    public Color activeColor;

    private void Start()
    {
        OnTabSelected(tabButtons[0]);
    }

    private void OnDisable()
    {
        OnTabSelected(tabButtons[0]);
    }

    public void Subscribe(TabButton button)
    {
        tabButtons.Add(button);
    }

    public void OnTabEnter(TabButton button)
    {
        ResetTabs();
        if (selectedTab != null && button != selectedTab)
        {
            HoverAnimation(button);
        }
    }
    
    public void OnTabExit(TabButton button)
    {
        ResetTabs();
    }
    
    public void OnTabSelected(TabButton button)
    {
        selectedTab = button;
        ResetTabs();
        ActiveAnimation(button);

        int index = button.transform.GetSiblingIndex();
        for (int i = 0; i < objectsToSwap.Count; i++)
        {
            if (i == index)
            {
                objectsToSwap[i].SetActive(true);
            }
            else
            {
                objectsToSwap[i].SetActive(false);
            }
        }
    }

    private void ResetTabs()
    {
        foreach (var button in tabButtons)
        {
            if (selectedTab != null && button == selectedTab)
            {
                continue;
            }
            IdleAnimation(button);
        }
    }

    private void IdleAnimation(TabButton button)
    {
        switch (tabAnimation)
        {
            case TabAnimationType.SwapSprites :
                button.background.sprite = tabIdle;
                break;
            case TabAnimationType.Shrink :
                button.Resize(idleSize);
                break;
            case TabAnimationType.ColorChange :
                button.background.color = idleColor;
                break;
        }
    }

    private void HoverAnimation(TabButton button)
    {
        switch (tabAnimation)
        {
            case TabAnimationType.SwapSprites :
                button.background.sprite = tabHover;
                break;
            case TabAnimationType.Shrink :
                button.Resize(hoverSize);
                break;
            case TabAnimationType.ColorChange :
                button.background.color = hoverColor;
                break;
        }
    }

    private void ActiveAnimation(TabButton button)
    {
        switch (tabAnimation)
        {
            case TabAnimationType.SwapSprites :
                button.background.sprite = tabActive;
                break;
            case TabAnimationType.Shrink :
                button.Resize(activeSize);
                break;
            case TabAnimationType.ColorChange :
                button.background.color = activeColor;
                break;
        }
    }
}
