using UnityEngine;

public class TabletCanvasActivator : MonoBehaviour
{
    [Header("References")]
    public GameObject holographicCanvas;
    public Camera mainCamera;

    [Header("Settings")]
    public float displayDistance = 0.8f;

    public void SetCanvasVisible(bool visible)
    {
        if (visible && (holographicCanvas == null || mainCamera == null))
        {
            Debug.LogError("Canvas or Main Camera is missing!");
            return;
        }

        if (holographicCanvas == null)
            return;

        if (visible)
            UpdateCanvasTransform();

        holographicCanvas.SetActive(visible);
    }

    private void LateUpdate()
    {
        if (holographicCanvas != null && holographicCanvas.activeSelf && mainCamera != null)
            UpdateCanvasTransform();
    }

    private void UpdateCanvasTransform()
    {
        Transform cam = mainCamera.transform;
        holographicCanvas.transform.position = cam.position + cam.forward * displayDistance;
        holographicCanvas.transform.rotation = cam.rotation;
    }
}
