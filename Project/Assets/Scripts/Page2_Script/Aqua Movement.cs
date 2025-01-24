using UnityEngine;

public class AquaController : MonoBehaviour
{
    public float speed = 10f;       //Here, i will be setting up the speed of the aqua
    public float rotationSpeed = 100f; // Here, i will be setting up the rotation speed of the aqua 
    private float smoothRotate;       // This is the mainly used for the vertical rotation

    void Update()
    {
        // Move Aqua forward/ and backward here 
        float moveZ = Input.GetAxis("Vertical") * speed * Time.deltaTime;

        // This will keep the rotation horizontal 
        float targetRotation = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        smoothRotate = Mathf.Lerp(smoothRotate, targetRotation, Time.deltaTime * 5f);

        // This is where, the actually rotation are being applied 
        transform.Translate(Vector3.forward * moveZ);
        transform.Rotate(0, smoothRotate, 0);

    }
}