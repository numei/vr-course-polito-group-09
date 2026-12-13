using UnityEngine;

public class TabletCanvasActivator : MonoBehaviour
{
    [Header("References")]
    public GameObject holographicCanvas;
    public Camera mainCamera;

    [Header("Settings")]
    public float displayDistance = 0.8f;

    private bool isFollowingCamera = false;

    public void ToggleCanvas()
    {
        if (holographicCanvas == null || mainCamera == null)
        {
            Debug.LogError("Canvas or Main Camera is missing!");
            return;
        }

        if (holographicCanvas.activeSelf)
        {
            holographicCanvas.SetActive(false);
            isFollowingCamera = false;
        }
        else
        {
            holographicCanvas.SetActive(true);
            isFollowingCamera = true;
            UpdateCanvasTransform();
        }
    }

    private void LateUpdate()
    {
        if (isFollowingCamera && holographicCanvas != null && mainCamera != null)
        {
            UpdateCanvasTransform();
        }
    }

    private void UpdateCanvasTransform()
    
    {
    Transform cam = mainCamera.transform;

    holographicCanvas.transform.position =
        cam.position + cam.forward * displayDistance;

    // 与相机保持相同旋转，避免左右镜像
    holographicCanvas.transform.rotation = cam.rotation;
    }
}