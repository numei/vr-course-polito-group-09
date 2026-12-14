using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

[RequireComponent(typeof(LocomotionProvider))]
public sealed class LocomotionAudio : MonoBehaviour
{
    public AudioSource cue;

    private LocomotionProvider provider;

    private void Awake() => provider = GetComponent<LocomotionProvider>();
    private void OnEnable() => provider.locomotionStarted += PlayCue;
    private void OnDisable() => provider.locomotionStarted -= PlayCue;

    private void PlayCue(LocomotionProvider source) => cue.Play();
}
