using UnityEngine;
using TMPro;

public class Credits : MonoBehaviour
{
    // Reference to the credits panel GameObject
    public GameObject creditsPanel;

    // Function to show the credits panel
    public void ShowCredits()
    {
        if (creditsPanel != null)
        {
            bool isActive = creditsPanel.activeSelf;
            creditsPanel.SetActive(!isActive);
        }
    }
}