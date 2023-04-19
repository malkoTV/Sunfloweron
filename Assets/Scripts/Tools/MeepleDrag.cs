using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gameplay;
using Managers;
using UnityEngine;
using UnityEngine.EventSystems;

public class MeepleDrag : ObjectDrag
{
    public float detectionDistance;
    private Meeple meeple;

    private void Awake()
    {
        meeple = GetComponent<Meeple>();
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        double distance = (meeple.tile.transform.position - transform.position).magnitude;
        bool colliding = distance <= detectionDistance;
        
        if (colliding)
        {
            //snap to the closest position
            Vertex closest = meeple.FindClosestVertex();
            if (closest != null)
            {
                transform.position = closest.transform.position;
            }
        }
        
        base.OnEndDrag(eventData);
    }
}
