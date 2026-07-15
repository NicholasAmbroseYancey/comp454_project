using UnityEngine;

// Attach this to an empty GameObject positioned in your scene (e.g. near the
// forest area) to play a looping ambient sound (wind, birds, etc.) in 3D space.
// You can place multiple of these around your scene for different zones
// (e.g. one for "near the forest" with wind, one for "near the house" with quieter sounds).
//
// Setup:
// 1. Create an empty GameObject, name it something like "Ambient_Wind_Forest".
// 2. Position it in the area you want the sound to emanate from.
// 3. Attach this script (it will auto-add an AudioSource).
// 4. Drag an audio clip (wind loop, forest ambience, etc.) into Ambient Clip.
//    Free sources: freesound.org, or Unity Asset Store has free ambience packs.
[RequireComponent(typeof(AudioSource))]
public class AmbientAudio : MonoBehaviour
{
    [Tooltip("Looping ambient sound clip, e.g. wind or forest ambience")]
    public AudioClip ambientClip;

    [Header("3D Spatial Settings")]
    [Tooltip("0 = fully 2D (heard everywhere equally), 1 = fully 3D (positional, fades with distance)")]
    [Range(0f, 1f)] public float spatialBlend = 1f;
    [Tooltip("Distance at which the sound is at full volume")]
    public float minDistance = 5f;
    [Tooltip("Distance at which the sound fades to silent")]
    public float maxDistance = 30f;
    [Range(0f, 1f)] public float volume = 0.5f;

    private AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = ambientClip;
        source.loop = true;
        source.playOnAwake = true;
        source.spatialBlend = spatialBlend;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.volume = volume;
        source.rolloffMode = AudioRolloffMode.Linear;
    }

    void Start()
    {
        if (ambientClip != null) source.Play();
    }
}
