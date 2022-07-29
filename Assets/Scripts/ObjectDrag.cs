using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    private Vector3 _gridSize;
    
    //start position
    private Vector3 startPos;
    //offset from center mouse position
    private float deltaX, deltaY;

    public void Initialize(Vector3 gridSize)
    {
        _gridSize = gridSize;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PanZoom.current.disabled = true;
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

    public void OnEndDrag(PointerEventData eventData)
    {
        SnapToGrid();
        
        PanZoom.current.disabled = false;
    }

    private void SnapToGrid()
    {
        Vector3 gridSize = _gridSize;
        Vector3 pos = transform.position;
        
        /*
        if (pos.x % gridSize.x < gridSize.x / 2f)
            pos.x = pos.x - pos.x % gridSize.x;
        else
            pos.x = pos.x + (gridSize.x - pos.x % gridSize.x);

        if (pos.y % gridSize.y < gridSize.y / 2)
            pos.y = pos.y - pos.y % gridSize.y;
        else
            pos.y = pos.y + (gridSize.y - pos.y % gridSize.y);
        */
        
        /*
        Vector3 newPos = new Vector3
        {
            x = pos.x - pos.x % gridSize.x,
            y = pos.y - pos.y % gridSize.y
        };*/

        pos.x += (float)((Math.Round(pos.x / gridSize.x) - pos.x / gridSize.x) * gridSize.x);
        pos.y += (float)((Math.Round(pos.y / gridSize.y) - pos.y / gridSize.y) * gridSize.y);
        
        transform.position = pos;
        
        //todo play snap audio
    }
}