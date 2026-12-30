using UnityEngine;
using UnityEngine.SceneManagement;
public class scoremanager : MonoBehaviour
{

    public static int score = 0;
    public int targetScore = 20;
    public string nextSceneName = "GoodEnding";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.CompareTag("Target"))
        {
            score++;
            Debug.Log(score);
            Destroy(other.gameObject);
            
            if (score >= targetScore)
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}
