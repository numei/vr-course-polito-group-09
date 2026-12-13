using UnityEngine;
using UnityEngine.UI;

public class MusicVolumeController : MonoBehaviour
{
    public AudioSource audioSource;
    public Scrollbar volumeScrollbar;

    void Start()
    {
        volumeScrollbar.value = audioSource.volume;
        volumeScrollbar.onValueChanged.AddListener(SetVolume);
    }

    void SetVolume(float value)
    {
        audioSource.volume = value;
    }
}