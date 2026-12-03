using UnityEngine;

[DisallowMultipleComponent]
public class DayNightMusicController : MonoBehaviour
{
    [SerializeField] private DayNightCycle cycle;
    [SerializeField] private AudioClip dayMusic;
    [SerializeField] private AudioClip nightMusic;
    [SerializeField] private AudioSource daySource;
    [SerializeField] private AudioSource nightSource;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.4f;
    [SerializeField, Range(0.5f, 1f)] private float duskStart = 0.78f;
    [SerializeField, Range(0.5f, 1f)] private float nightStart = 0.86f;
    [SerializeField, Range(0f, 0.5f)] private float dawnStart = 0.20f;
    [SerializeField, Range(0f, 0.5f)] private float dayStart = 0.30f;

    private void Awake()
    {
        if (cycle == null)
            cycle = GetComponent<DayNightCycle>();
        if (cycle == null)
            cycle = FindFirstObjectByType<DayNightCycle>();

        ConfigureSource(daySource, dayMusic);
        ConfigureSource(nightSource, nightMusic);
        ApplyMix();

        if (daySource != null && daySource.clip != null && !daySource.isPlaying)
            daySource.Play();
        if (nightSource != null && nightSource.clip != null && !nightSource.isPlaying)
            nightSource.Play();
    }

    private void Update()
    {
        ApplyMix();
    }

    private void ConfigureSource(AudioSource source, AudioClip clip)
    {
        if (source == null)
            return;

        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.ignoreListenerPause = false;
    }

    private void ApplyMix()
    {
        if (cycle == null)
            return;

        float time = cycle.timeOfDay;
        float nightBlend;

        if (time >= nightStart || time < dawnStart)
            nightBlend = 1f;
        else if (time >= duskStart && time < nightStart)
            nightBlend = Mathf.InverseLerp(duskStart, nightStart, time);
        else if (time >= dawnStart && time < dayStart)
            nightBlend = 1f - Mathf.InverseLerp(dawnStart, dayStart, time);
        else
            nightBlend = 0f;

        if (daySource != null)
            daySource.volume = musicVolume * (1f - nightBlend);
        if (nightSource != null)
            nightSource.volume = musicVolume * nightBlend;
    }
}
