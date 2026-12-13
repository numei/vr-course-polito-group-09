using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TabletScreenActivation : MonoBehaviour
{
    [Header("References")]
    public TabletCanvasActivator canvasActivator;
    public XRGrabInteractable tabletGrab;

    private void OnEnable()
    {
        if (tabletGrab == null || canvasActivator == null)
            return;

        tabletGrab.selectEntered.AddListener(UpdateCanvasVisibility);
        tabletGrab.selectExited.AddListener(UpdateCanvasVisibility);
        UpdateCanvasVisibility();
    }

    private void OnDisable()
    {
        if (tabletGrab != null)
        {
            tabletGrab.selectEntered.RemoveListener(UpdateCanvasVisibility);
            tabletGrab.selectExited.RemoveListener(UpdateCanvasVisibility);
        }

        if (canvasActivator != null)
            canvasActivator.SetCanvasVisible(false);
    }

    private void UpdateCanvasVisibility(BaseInteractionEventArgs _ = null)
    {
        bool heldByHand = tabletGrab.interactorsSelecting.Exists(interactor =>
            interactor is XRBaseInputInteractor hand && hand.handedness != InteractorHandedness.None);
        canvasActivator.SetCanvasVisible(heldByHand);
    }
}
