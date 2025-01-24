// Here, these are some of import library // Script1
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// This is the script, which will be inserted into every Planets such as earth, mars, moon
// This script will allow player  to move, see and do the movement with the camera 


public class PlanetExploring : MonoBehaviour // This actually set up the class of PlanetExploring
{
    public float speed_Player = 5f;      // Here, i will be  setting the actual speed of the camera, you can actually change into the inspector 
    public float lookSpeed_Player = 2f;   //  Here, i will be setting the sensitivity of the camera, so the movement of the movement 
    

    // Here, i will be tracking current rotation of the player
    private float horizontal_R = 0f; // Horizontal rotation of the player
    private float Vertical = 0f; // Vertical rotation  of the player 


//// Update will be called per frame 
    void Update()
    {
        // Movement controls 
        // i will be getting input from key or the WASD
        float moveX = Input.GetAxis("Horizontal") * speed_Player * Time.deltaTime;  // Horizontal movement
        float moveZ = Input.GetAxis("Vertical") * speed_Player * Time.deltaTime; // moving front and back code 

        transform.Translate(moveX, 0, moveZ);

        // Mouse rotation 
        horizontal_R += Input.GetAxis("Mouse X") * lookSpeed_Player; // left/right movement 
        Vertical -= Input.GetAxis("Mouse Y") * lookSpeed_Player;  // up and down rotation
        Vertical = Mathf.Clamp(Vertical, -90f, 90f); //  preventing the camera from flipping upside down

        transform.localEulerAngles = new Vector3(Vertical, horizontal_R, 0); // updated rotation to the player or camera
    } 
}
