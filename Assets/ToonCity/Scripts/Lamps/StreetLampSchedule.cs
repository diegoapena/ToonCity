using UnityEngine;

public class StreetLampSchedule : MonoBehaviour
{
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private string lampGroupName = "ToonCity Lighting - Street Lamps";
    [SerializeField, Range(0f, 1f)] private float sunsetStart = 0.68f;
    [SerializeField, Range(0f, 1f)] private float sunriseEnd = 0.30f;

    private Light[] streetLamps;
    private bool lastLightsState;

    private void Awake()
    {
        if (dayNightCycle == null)
            dayNightCycle = FindFirstObjectByType<DayNightCycle>();

        GameObject lampGroup = GameObject.Find(lampGroupName);
        if (lampGroup != null)
            streetLamps = lampGroup.GetComponentsInChildren<Light>(true);

        UpdateLampState(true);
    }

    private void Update()
    {
        UpdateLampState(false);
    }

    private void UpdateLampState(bool force)
    {
        if (dayNightCycle == null || streetLamps == null)
            return;

        float time = dayNightCycle.timeOfDay;
        bool shouldBeOn = time >= sunsetStart || time < sunriseEnd;
        if (!force && shouldBeOn == lastLightsState)
            return;

        lastLightsState = shouldBeOn;
        for (int i = 0; i < streetLamps.Length; i++)
        {
            if (streetLamps[i] != null)
                streetLamps[i].enabled = shouldBeOn;
        }
    }
}
