// Here, i will ve importing libaray Script3

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneLoading; // Name of the scene to load, here with the private.

    // Function to load the assigned scene
    public void LoadAssignedScenefunction()
    {

        // This is the actual if statment, is has isnull, this help check if sceneLoading is empty or not
        if (!string.IsNullOrEmpty(sceneLoading))
        {
            // log for the for debugging purposes
            Debug.Log($" Scene is loding scene: {sceneLoading}");
            SceneManager.LoadScene(sceneLoading); // This is for the scene manger, helping to load actual stored in sceneLoading 
        }
    }

    // Function to load a scene by passing the name directly
    public void LoadSceneBysceneName(string scene_Name)
    {
        // This is the actual if statment, is has isnull, this help check if sceneLoading is empty or not
        if (!string.IsNullOrEmpty(scene_Name))
        {
              // log for the for debugging purposes
            Debug.Log($"Loading scene: {scene_Name}");
            /// This is for the scene manger, helping to load actual name provided in sceneName
            SceneManager.LoadScene(scene_Name);
        }
    }
}