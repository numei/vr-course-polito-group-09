using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TabletCanvasActivator : MonoBehaviour
{
    [Header("References")]
    public GameObject holographicCanvas;
    public Camera mainCamera;

    [Header("Settings")]
    public float displayDistance = 0.8f;

    private int environmentMask;
    private XRGrabInteractable canvasGrab;
    private Vector3 baseScale;
    private float halfHeight;

    private void Awake()
    {
        if (holographicCanvas == null)
            return;

        environmentMask = LayerMask.GetMask("Default");
        canvasGrab = holographicCanvas.GetComponent<XRGrabInteractable>();
        baseScale = holographicCanvas.transform.localScale;
        if (holographicCanvas.transform is RectTransform panel)
            halfHeight = panel.rect.height * panel.lossyScale.y * 0.5f;
    }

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
        // Let the XR ray move the panel until the player releases it.
        if (canvasGrab != null && canvasGrab.isSelected)
            return;

        if (holographicCanvas != null && holographicCanvas.activeSelf && mainCamera != null)
            UpdateCanvasTransform();
    }

    private void UpdateCanvasTransform()
    {
        Transform cam = mainCamera.transform;
        Vector3 position = cam.position + cam.forward * displayDistance;
        float scale = 1f;

        // A downward gaze can put the menu inside the desk. Check its lower edge
        // against the environment and bring the panel above the surface.
        Vector3 lowerEdge = cam.forward * displayDistance - cam.up * halfHeight;
        if (displayDistance > 0f && Physics.Raycast(cam.position, lowerEdge, out var hit,
                lowerEdge.magnitude, environmentMask, QueryTriggerInteraction.Ignore)
            && hit.normal.y > 0.7f)
        {
            float distance = Mathf.Min(displayDistance, 0.46f);
            // Leave room for the title when lifting the panel up in the field of view.
            scale = 0.72f * distance / displayDistance;
            position = cam.position + cam.forward * distance;
            position.y = Mathf.Max(position.y, hit.point.y + halfHeight * scale + 0.03f);
        }

        holographicCanvas.transform.SetPositionAndRotation(position, cam.rotation);
        holographicCanvas.transform.localScale = baseScale * scale;
    }
}
