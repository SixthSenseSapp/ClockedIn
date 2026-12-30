using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SwitchGames : MonoBehaviour
{
    public GameObject player;
    public Rigidbody playerRB;
    // Start is called before the first frame update
    void Start()
    {
        player.gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            if (Input.GetKey(KeyCode.E))
            {
                Cursor.lockState = CursorLockMode.None;
                SceneManager.LoadScene("Computer Screen");
            }
        }
        
    }
}
