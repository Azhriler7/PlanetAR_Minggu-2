using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TracableAR : DefaultObserverEventHandler
{
    private bool marker;

    // OnTrackingFound
    protected override void OnTrackingFound()
    {
        marker = true;
        base.OnTrackingFound();
    }

    // OnTrackingLost
    protected override void OnTrackingLost()
    {
        marker = false;
        base.OnTrackingLost();
    }

    // getMarker
    public bool getMarker()
    {
        return marker;
    }
}