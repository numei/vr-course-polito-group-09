using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public sealed class GrabAudioFeedback : MonoBehaviour
{
    public AudioSource handling;
    public AudioClip release;
    [Range(0, 1)] public float releaseVolume = 0.55f;

    private XRGrabInteractable grab;

    private void Awake() => grab = GetComponent<XRGrabInteractable>();

    private void OnEnable()
    {
        grab.selectEntered.AddListener(PickUp);
        grab.selectExited.AddListener(PutDown);
    }

    private void OnDisable()
    {
        grab.selectEntered.RemoveListener(PickUp);
        grab.selectExited.RemoveListener(PutDown);
    }

    // Socket transfers have their own cues. Only hands make handling sounds.
    private void PickUp(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRBaseInputInteractor)
            handling.PlayOneShot(handling.clip);
    }

    private void PutDown(SelectExitEventArgs args)
    {
        if (handling.isActiveAndEnabled && args.interactorObject is XRBaseInputInteractor)
            handling.PlayOneShot(release, releaseVolume);
    }
}
