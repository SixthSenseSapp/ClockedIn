using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class ClearRetroTexture : MonoBehaviour
{
    private Camera cam;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
        RenderPipelineManager.beginCameraRendering += OnBeginCamera;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
    }

    void OnBeginCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera == cam && cam.targetTexture != null)
        {
            // Forces the Render Texture to clear completely to your background color
            Graphics.SetRenderTarget(cam.targetTexture);
            GL.Clear(true, true, cam.backgroundColor);
        }
    }
}
