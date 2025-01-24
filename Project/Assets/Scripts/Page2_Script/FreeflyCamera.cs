using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
    public Transform target_aqua1;   // Here, i will be setting the actual target, of the camera, which need to be followed, in this case aqua 
    public Vector3 offset = new Vector3(0, 5, -15); // see the off set for the aqua
    public float smoothSpeed = 0.125f; // setting up the speed 

    void LateUpdate()
    {
        // This if statment will be executed once the target has been inputted   
        if (target_aqua1 != null)
        {
            // Calculate desired position
            Vector3 desiredPosition = target_aqua1.position + offset;

            // This will move  the camera smoothly 
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

            // This part will ensure, that aqua is included and always been looked 
            transform.LookAt(target_aqua1);
        }
    }
}