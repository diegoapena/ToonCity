using UnityEngine;

[DisallowMultipleComponent]
public class MenuMusicController : MonoBehaviour
{
    [SerializeField] private AudioClip menuMusic;
    [SerializeField, Range(0f, 1f)] private float volume = 0.45f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.clip = menuMusic;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = volume;
        source.ignoreListenerPause = false;
    }

    private void Start()
    {
        if (source.clip != null && !source.isPlaying)
            source.Play();
    }
}
