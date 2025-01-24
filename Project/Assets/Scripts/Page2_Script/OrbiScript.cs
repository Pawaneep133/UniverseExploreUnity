// These are some of the libraries
//scri
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// This is the script, mainly for to move the planent, in different direction like in real solar system 

public class OrbiScript : MonoBehaviour
{
     public Transform centerObjects_Variable;  // The main center planet, which will be sun
    public float orbitSpeed = 10f;  // Here, i will be making variable, where the actual speed of the orbit will be set 
    public float orbitDistanceyes = 10f; // Here, i will be making another variable, which will set the actual distance between the Planet 



     void Update()
    {


        // this if statment checks  if the sun or center object is being set or not 
        if (centerObjects_Variable != null)
        {
            // Here, this will help in roatating the planents with the positions 
            transform.RotateAround(centerObjects_Variable.position, Vector3.up, orbitSpeed * Time.deltaTime);

            // Here, this would help in maintaining  the distance betwen the planets
            Vector3 direction = (transform.position - centerObjects_Variable.position).normalized;
            transform.position = centerObjects_Variable.position + direction * orbitDistanceyes;
        }
    }
}