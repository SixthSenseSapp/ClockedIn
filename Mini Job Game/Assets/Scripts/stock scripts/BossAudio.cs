using UnityEngine;
using TMPro;

public class BossAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public TextMeshProUGUI promptText;
    private bool playerInRange = false;

    void Start()
    {
        if (promptText != null)
        {
            promptText.text = "Press E to speak";
            promptText.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptText != null) promptText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptText != null) promptText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (audioSource != null) audioSource.Play();
        }
    }
}
