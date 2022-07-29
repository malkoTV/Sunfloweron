using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PanZoom : MonoBehaviour
{
    public static PanZoom current;
    public bool disabled = true;
    
    Vector3 touchPos;
    public float zoomMin = 2;
    public float zoomMax = 5;
    public float zoomSpeed = 3;
    bool multiTouch ;

    [SerializeField]
    public float leftLimit;
    [SerializeField]
    public float rightLimit;
    [SerializeField]
    public float bottomLimit;
    [SerializeField]
    public float upperLimit;

    private Camera cam;

    private bool overUI;

    // Start is called before the first frame update
    void Awake()
    {
        cam = GetComponent<Camera>();
        current = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (disabled)
        {
            return;
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            if (IsPointerOverUIObject())
            {
                overUI = true;
                return;
            }
            else
            {
                overUI = false;
            }
            
            if (EventSystem.current.IsPointerOverGameObject(0))
            {
                return;
            }
            
            touchPos = cam.ScreenToWorldPoint(Input.mousePosition);
            multiTouch = false;
        }

        if (!overUI)
        {

            if (Input.touchCount == 2)
            {
                multiTouch = true;
                Touch touchZero = Input.GetTouch(0);
                Touch touchOne = Input.GetTouch(1);

                if (EventSystem.current.IsPointerOverGameObject(touchZero.fingerId))
                {
                    return;
                }

                if (EventSystem.current.IsPointerOverGameObject(touchOne.fingerId))
                {
                    return;
                }

                Vector2 touchZeroLastPos = touchZero.position - touchZero.deltaPosition;
                Vector2 touchOneLastPos = touchOne.position - touchOne.deltaPosition;

                float distTouch = (touchZeroLastPos - touchOneLastPos).magnitude;
                float currentDistTouch = (touchZero.position - touchOne.position).magnitude;

                float difference = currentDistTouch - distTouch;

                Zoom(difference * 0.01f);


            }
            else if (Input.GetMouseButton(0) && multiTouch == false)
            {
                if (EventSystem.current.IsPointerOverGameObject(0))
                {
                    return;
                }
                
                Vector3 direction = touchPos - cam.ScreenToWorldPoint(Input.mousePosition);
                cam.transform.position += direction;
            }
        }

        Zoom(Input.GetAxis("Mouse ScrollWheel") * zoomSpeed);

        transform.position = new Vector3
        (
            Mathf.Clamp(transform.position.x, leftLimit, rightLimit),
            Mathf.Clamp(transform.position.y, bottomLimit, upperLimit),
            transform.position.z
        );
    }
    
    public static bool IsPointerOverUIObject()
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
        eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);

        for (int i = 0; i < results.Count; i++)
        {
            if (results[i].gameObject.layer == 5) //5 = UI layer
            {
                return true;
            }
        }

        return false;
    }
    
    void Zoom(float increment)
    {
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - increment, zoomMin, zoomMax);
    }

    public void Focus(Vector3 position)
    {
        Vector3 newPos = new Vector3(position.x, position.y, transform.position.z);
        LeanTween.move(gameObject, newPos, 0.2f);

        transform.position = new Vector3
        (
            Mathf.Clamp(transform.position.x, leftLimit, rightLimit),
            Mathf.Clamp(transform.position.y, bottomLimit, upperLimit),
            transform.position.z
        );

        touchPos = transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Vector3 center = new Vector3();
        center.x = (rightLimit - Mathf.Abs(leftLimit)) / 2.0f;
        center.y = (upperLimit - Mathf.Abs(bottomLimit)) / 2.0f;
        
        Vector3 size = new Vector3();
        size.x = rightLimit - leftLimit;
        size.y = upperLimit - bottomLimit;
        
        Gizmos.DrawWireCube(center, size);
    }
}
