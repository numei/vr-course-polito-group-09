using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TabletScreenActivation : MonoBehaviour
{
    [Header("References")]
    public TabletCanvasActivator canvasActivator;
    public XRGrabInteractable tabletGrab;

    private void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            return;
        }

        if (tabletGrab == null)
        {
            Debug.LogError("Tablet Grab reference is missing!");
            return;
        }

        if (!tabletGrab.isSelected)
        {
            Debug.Log("Please grab the tablet first.");
            return;
        }

        if (canvasActivator != null)
        {
            canvasActivator.ToggleCanvas();
        }
        else
        {
            Debug.LogError("Canvas Activator reference is missing!");
        }
    }
}