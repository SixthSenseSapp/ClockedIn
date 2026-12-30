using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryTab : MonoBehaviour
{
    public void NextScene()
    {
        SceneManager.LoadScene("Fire Game");
    }
}