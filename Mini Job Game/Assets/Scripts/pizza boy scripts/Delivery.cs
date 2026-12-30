using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Delivery : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    public float timeRemaining = 10;
    public bool timeIsRunning = false; 
    public TextMeshProUGUI timerText;
    // Start is called before the first frame update
    void Start()
    {
        timeIsRunning = true;
        UpdateScoreText();
    }

    // Update is called once per frame
    void Update()
    {
        if (timeIsRunning && timeRemaining > 0)
        {
        timeRemaining -= Time.deltaTime; 
        }
        else if (timeRemaining <= 0)
        {
        timeIsRunning = false; 
        SceneManager.LoadScene(6);
        }
        DisplayTime(timeRemaining);
        if (score >= 20)
        {
            SceneManager.LoadScene(5);
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Delivery")
        {
            
            Destroy(other.gameObject);

            IncreaseScore();
            UpdateScoreText();
        }
        
    }

    private void IncreaseScore()
    {
        score++;
    }


    private void UpdateScoreText()
    {
        scoreText.text = "Pizza's Delivered: " + score;
    }

}
