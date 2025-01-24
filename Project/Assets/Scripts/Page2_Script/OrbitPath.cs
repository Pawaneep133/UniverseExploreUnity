using UnityEngine;

public class SimpleTrail : MonoBehaviour
{
    private LineRenderer lineRenderer; // Here, i will be set the lineRenderer
    private int pointsCount = 0;      // this will keep the track point of the line 

    void Start()
    {
        // Here, i will get the LineRenderer on the planent 
        lineRenderer = GetComponent<LineRenderer>();

        // the line will start not point
        lineRenderer.positionCount = 0;
    }

    void Update()
    {
        // the line will move eventually, as this part will allow, to get the current position of the planent 
        pointsCount++;
        lineRenderer.positionCount = pointsCount;
        lineRenderer.SetPosition(pointsCount - 1, transform.position);
    }
}