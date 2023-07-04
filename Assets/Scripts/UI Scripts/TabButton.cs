using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class TabButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public TabGroup tabGroup;
    
    [NonSerialized] public Image background;
    private RectTransform rectTransform;
    private Vector3 originalSize;
    
    // Start is called before the first frame update
    void Awake()
    {
        background = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        originalSize = rectTransform.localScale;
        tabGroup.Subscribe(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        tabGroup.OnTabEnter(this);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        tabGroup.OnTabSelected(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tabGroup.OnTabExit(this);
    }

    public void Resize(float coefficient)
    {
        rectTransform.localScale = originalSize * coefficient;
    }
}
