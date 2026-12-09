using UnityEngine;

public class Trackable : DefaultObserverEventHandler
{
    public Transform TheCanvas;

    protected override void OnTrackingFound()
    {
        base.OnTrackingFound();
        TheCanvas.gameObject.SetActive(true);
    }

    protected override void OnTrackingLost()
    {
        base.OnTrackingLost();
        TheCanvas.gameObject.SetActive(false);
    }
}