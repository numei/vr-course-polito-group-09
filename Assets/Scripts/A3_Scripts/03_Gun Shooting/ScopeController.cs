using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public class ScopeController : MonoBehaviour
{
    [Header("Scope References")]
    [SerializeField] private GameObject scopeOverlay;
    [SerializeField] private Camera scopeCamera;

    [Header("Input")]
    [SerializeField] private Key aimKey = Key.Z;

    private XRGrabInteractable gunGrab;
    private bool isAiming;

    private void Awake()
    {
        gunGrab = GetComponent<XRGrabInteractable>();
    }

    private void Start()
    {
        SetAiming(false);
    }

    private void Update()
    {
        bool aimPressed = Keyboard.current != null && Keyboard.current[aimKey].isPressed &&
            gunGrab.interactorsSelecting.Exists(interactor =>
                interactor is XRBaseInputInteractor hand && hand.handedness != InteractorHandedness.None);

        if (aimPressed != isAiming)
        {
            SetAiming(aimPressed);
        }
    }

    private void SetAiming(bool aiming)
    {
        isAiming = aiming;

        // Show or completely hide the entire scope UI
        scopeOverlay.SetActive(aiming);

        // Enable or disable the scope camera
        scopeCamera.enabled = aiming;

        Debug.Log(aiming
            ? "SCOPE ON"
            : "SCOPE OFF - UI HIDDEN");
    }

    private void OnDisable()
    {
        isAiming = false;

        if (scopeOverlay != null)
            scopeOverlay.SetActive(false);

        if (scopeCamera != null)
            scopeCamera.enabled = false;
    }
}
