using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BottleGrabStateManager : MonoBehaviour
{
    [Header("Grab Interactables")]
    public XRGrabInteractable bodyGrab;
    public XRGrabInteractable capGrab;

    // The socket should take the complete bottle, never the cap.
    private readonly XRSelectFilterDelegate capSelect = new XRSelectFilterDelegate((hand, _) => IsHand(hand));
    private readonly XRHoverFilterDelegate capHover = new XRHoverFilterDelegate((hand, _) => IsHand(hand));
    private Pose closedPose;

    private static bool IsHand(IXRInteractor interactor) =>
        interactor is XRBaseInputInteractor hand && hand.handedness != InteractorHandedness.None;

    private void Awake()
    {
        closedPose = new Pose(capGrab.transform.localPosition, capGrab.transform.localRotation);
        capGrab.enabled = false;
    }

    private void OnEnable()
    {
        capGrab.selectFilters.Add(capSelect);
        capGrab.hoverFilters.Add(capHover);
        capGrab.selectExited.AddListener(ReturnCap);
        bodyGrab.selectEntered.AddListener(UpdateCap);
        bodyGrab.selectExited.AddListener(UpdateCap);
        UpdateCap();
    }

    private void OnDisable()
    {
        bodyGrab.selectEntered.RemoveListener(UpdateCap);
        bodyGrab.selectExited.RemoveListener(UpdateCap);
        capGrab.enabled = false;
        capGrab.selectExited.RemoveListener(ReturnCap);
        capGrab.hoverFilters.Remove(capHover);
        capGrab.selectFilters.Remove(capSelect);
    }

    private void UpdateCap(BaseInteractionEventArgs _ = null)
    {
        capGrab.enabled = bodyGrab.interactorsSelecting.Exists(IsHand);
    }

    private void ReturnCap(SelectExitEventArgs _)
    {
        // XRGrabInteractable restores the original parent before selectExited.
        capGrab.transform.SetLocalPositionAndRotation(closedPose.position, closedPose.rotation);
    }
}
