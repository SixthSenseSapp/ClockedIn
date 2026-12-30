using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class Badendingtimer : MonoBehaviour
{
    public float startTime = 60f;

    public TextMeshProUGUI  tmpText;

    private float currentTime;
    private bool isRunning = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTime = startTime;
        UpdateDisplay();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;
            OnTimerEnd();
        }
        UpdateDisplay();
    }


    void UpdateDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        string timeString = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (tmpText != null)
        {
            tmpText.text = timeString;
        }
    }

    void OnTimerEnd()
    {
        SceneManager.LoadScene(12);
    }
}
