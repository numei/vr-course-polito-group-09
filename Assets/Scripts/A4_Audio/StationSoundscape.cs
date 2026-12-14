using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public sealed class StationSoundscape : MonoBehaviour
{
    [Header("Opening music")]
    public AudioMixerSnapshot cabin;
    [Min(0)] public float introSeconds = 4f;
    [Min(0)] public float fadeSeconds = 10f;

    [Header("Airlock")]
    public Transform head;
    public Transform outerHatch;
    public AudioSource cabinLoop;
    public AudioSource breathingLoop;

    private float cabinVolume;
    private float breathingVolume;
    private float exteriorMix;

    private void Awake()
    {
        cabinVolume = cabinLoop.volume;
        breathingVolume = breathingLoop.volume;
        breathingLoop.volume = 0f;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(introSeconds);
        cabin.TransitionTo(fadeSeconds);
    }

    private void LateUpdate()
    {
        // Fade across the last metre of the airlock. Follow the headset even during teleportation.
        float distance = Vector3.Dot(head.position - outerHatch.position, outerHatch.forward);
        float target = Mathf.InverseLerp(-1f, 0f, distance);
        if (exteriorMix == target)
            return;

        exteriorMix = Mathf.MoveTowards(exteriorMix, target, Time.deltaTime * 2f);
        cabinLoop.volume = cabinVolume * Mathf.Sqrt(1f - exteriorMix);
        breathingLoop.volume = breathingVolume * Mathf.Sqrt(exteriorMix);
    }
}
