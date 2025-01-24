// Here, these are some of import library // Script2
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



// This is the actual script which make sure, the camera is above the terrian 


public class CameraTerrainConstraints : MonoBehaviour
{
    public Terrain terrain;  // This is the actual terrian, which is in the actual scenes 
    public float minHeightAboveTerrain_Camera= 1f;  // Minimum height above the terrain
    public float maxCameraHeight_Camera = 100f;  // Maximum height for the camera

    void LateUpdate()
    {
        

        // Here, i will be getting the current Position of the camera 
        Vector3 cameraPosition = transform.position;

        // calculating the height of the terrain directly under the camera’s current X and Z coordinates.
        float terrainHeightfull = terrain.SampleHeight(cameraPosition);

        
        cameraPosition.y = Mathf.Max(
            terrainHeightfull + minHeightAboveTerrain_Camera, // Minimum allowed height
            Mathf.Min(cameraPosition.y, maxCameraHeight_Camera) // Max allowed height
        );

        // Apply the position here 
        transform.position = cameraPosition; 
    }
}