using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene management

public class SceneSwitcher : MonoBehaviour
{
    // Name of the scene you want to load (can be set in the Inspector)
    public string sceneToLoadName; 

    void Update()
    {
        // Check if the 'E' key is pressed down in this frame
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            NextScene();
        }
    }

    public void NextScene()
    {
        SceneManager.LoadScene("GoodEnding");
    }
}
