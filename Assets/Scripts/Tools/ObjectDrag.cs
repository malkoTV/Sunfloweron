using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    private bool snapToGrid;
    private Vector3 gridSize;
    private Action endDrag;
    
    //start position
    private Vector3 startPos;
    //offset from center mouse position
    private float deltaX, deltaY;

    public Collider2D collider2D;

    public void Initialize(Vector3 gridSize)
    {
        this.gridSize = gridSize;
        snapToGrid = true;
    }

    public void Initialize(Vector3 gridSize, Action onEndDrag)
    {
        this.gridSize = gridSize;
        endDrag = onEndDrag;
        snapToGrid = true;
    }

    public void Initialize(Action onEndDrag)
    {
        endDrag = onEndDrag;
    }

    private void Start()
    {
        if (snapToGrid)
        {
            SnapToGrid();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PanZoom.Current.disabled = true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //save start position
        startPos = Input.mousePosition;
        //convert it from screen to world coordinates
        startPos = Camera.main.ScreenToWorldPoint(startPos);

        //calculate offsets
        deltaX = startPos.x - transform.position.x;
        deltaY = startPos.y - transform.position.y;
    }

    public void OnDrag(PointerEventData eventData)
    {
        //get the current position of the mouse (touch) and convert to world
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //calculate the new position by subtracting the offset
        Vector3 pos = new Vector3(mousePos.x - deltaX, mousePos.y - deltaY);

        transform.position = pos;
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if (snapToGrid)
        {
            SnapToGrid();
        }

        endDrag?.Invoke();

        PanZoom.Current.disabled = false;
    }

    private void SnapToGrid()
    {
        Vector3 gridSize = this.gridSize;
        Vector3 pos = transform.position;

        pos.x += (float)((Math.Round(pos.x / gridSize.x) - pos.x / gridSize.x) * gridSize.x);
        pos.y += (float)((Math.Round(pos.y / gridSize.y) - pos.y / gridSize.y) * gridSize.y);
        
        transform.position = pos;
        
        AudioManager.PlaySound("Snap");
    }

    private void OnDisable()
    {
        if(collider2D != null) Destroy(collider2D);
    }
}