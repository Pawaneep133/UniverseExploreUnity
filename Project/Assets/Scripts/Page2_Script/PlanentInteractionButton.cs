using UnityEngine;
using UnityEngine.SceneManagement;



// This is the actual script which will be used into the exploration scene, the user can click.
// Users will be loaded to different planent 
// yellow colour will be appear
public class PlanetTouchInteraction : MonoBehaviour
{
    public string sceneToLoad; // Set up the name of the scene, which will be loaded once colour
    public Color highlightColor = Color.yellow; // when touch, a yellow colour appear 
    private Renderer planetRenderer; // planetRenderer
    private Color originalColor; // To store the real color of the planet. texture

    private void Start()
    {
        //  Cache the renderer
        planetRenderer = GetComponent<Renderer>(); // Attached the Renderer to the object, which is texture
        if (planetRenderer != null) // This if statment check if planetRenderer loaded, if it is 
        {
            originalColor = planetRenderer.material.color; // if it is load,  save into the object
        }
        
    }




    private void OnMouseEnter()
    {
        // Highlight the planet when hovered over, so that user can see which planet selected 
        if (planetRenderer != null)
        {
            planetRenderer.material.color = highlightColor; // change the material colour to orginal colour
        }
    }

    private void OnMouseExit()
    {
        // Reset the planet's color when the mouse leaves from mars etc
        if (planetRenderer != null)
        {
            planetRenderer.material.color = originalColor; // reset to the orginal colour or the texture 
        }
    }

    private void OnMouseDown()
    {
        // The scene will be loaded with this, once clicked onto the any object, such as mars 
        HandleInteraction();
    }


    private void Update()
    {
        // Handle touch input for mobile users
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Ended)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider.gameObject == gameObject)
                    {
                        HandleInteraction();
                    }
                }
            }
        }
    }




// This script mainly be used in the interaction of scene loading  
    private void HandleInteraction()
    {
        // this if statment check if the scene load name is being inputted
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.Log($"Loading scene: {sceneToLoad}");
            SceneManager.LoadScene(sceneToLoad); // if it is, the scene will be loaded with SceneManager 
        }
      
}

}