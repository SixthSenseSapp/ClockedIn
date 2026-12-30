using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
    public Camera[] cameras;
    private int currentCameraIndex = 0;
    

    void Start()
    {
        SwitchToCamera(currentCameraIndex);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentCameraIndex = (currentCameraIndex + 1) % cameras.Length;
            SwitchToCamera(currentCameraIndex);
        }
    }

    void SwitchToCamera(int index)
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].gameObject.SetActive(i == index);
        }
    }

    public Camera screenCamera;
    public Camera clientsCamera;

    void OnMouseDown()
    {
        SwitchToClientsCamera();
    }

    void SwitchToClientsCamera()
    {
        if (screenCamera != null && clientsCamera != null)
        {
            screenCamera.gameObject.SetActive(false);
            clientsCamera.gameObject.SetActive(true);
        }
    }
}