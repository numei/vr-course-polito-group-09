using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public sealed class BottleDrinkAudio : MonoBehaviour
{
    public Transform head;
    public Transform bottleOpening;
    public XRGrabInteractable cap;
    public Collider capCollider;
    public AudioSource sip;

    private bool atMouth;

    private void LateUpdate()
    {
        // The cap can only be lifted while the other hand holds the bottle.
        if (!cap.isSelected || Vector3.Distance(capCollider.bounds.center, bottleOpening.position) < 0.04f)
        {
            atMouth = false;
            return;
        }

        Vector3 mouth = head.TransformPoint(0f, -0.08f, 0.06f);
        float distance = Vector3.Distance(bottleOpening.position, mouth);
        if (distance > 0.24f)
            atMouth = false;
        else if (!atMouth && distance < 0.16f)
        {
            atMouth = true;
            // A new approach restarts the cue even if the previous swallow is still audible.
            sip.Play();
        }
    }
}
