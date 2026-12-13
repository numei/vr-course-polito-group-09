using UnityEngine;
using UnityEngine.InputSystem;

public class ScopeController : MonoBehaviour
{
    [Header("Scope References")]
    [SerializeField] private GameObject scopeOverlay;
    [SerializeField] private Camera scopeCamera;

    [Header("Input")]
    [SerializeField] private Key aimKey = Key.Z;

    private bool isAiming;

    private void Start()
    {
        SetAiming(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            SetAiming(false);
            return;
        }

        bool aimPressed = Keyboard.current[aimKey].isPressed;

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
        if (scopeOverlay != null)
            scopeOverlay.SetActive(false);

        if (scopeCamera != null)
            scopeCamera.enabled = false;
    }
}