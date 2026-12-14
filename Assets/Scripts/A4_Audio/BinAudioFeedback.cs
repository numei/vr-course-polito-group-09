using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(TriggerZone))]
public sealed class BinAudioFeedback : MonoBehaviour
{
    public AudioSource accepted;
    public AudioSource rejected;

    private TriggerZone zone;

    private void Awake() => zone = GetComponent<TriggerZone>();
    private void OnEnable() => zone.OnEnterEvent.AddListener(Confirm);
    private void OnDisable() => zone.OnEnterEvent.RemoveListener(Confirm);

    private void Confirm(GameObject debris) => accepted.Play();

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != zone.targetTag && !rejected.isPlaying &&
            other.GetComponentInParent<XRGrabInteractable>() != null)
            rejected.Play();
    }
}
