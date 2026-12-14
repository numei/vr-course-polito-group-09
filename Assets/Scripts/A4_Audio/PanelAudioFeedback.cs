using UnityEngine;

public sealed class PanelAudioFeedback : MonoBehaviour
{
    public AudioSource opening;
    public AudioSource closing;
    public AudioSource volumeTick;

    private void OnEnable() => opening.Play();

    private void OnDisable()
    {
        // The closing sound lives on an object that stays active after the panel hides.
        if (closing != null && closing.isActiveAndEnabled)
            closing.Play();
    }

    public void VolumeChanged(float value)
    {
        if (!volumeTick.isPlaying)
            volumeTick.Play();
    }
}
