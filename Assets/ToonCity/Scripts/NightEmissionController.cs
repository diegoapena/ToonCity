using System.Collections.Generic;
using UnityEngine;

public class NightEmissionController : MonoBehaviour
{
    [SerializeField] private DayNightCycle dayNightCycle;

    [SerializeField, Range(0f, 1f)] private float turnOnAt = 0.78f;
    [SerializeField, Range(0f, 1f)] private float turnOffAt = 0.30f;

    [SerializeField, ColorUsage(true, true)]
    private Color nightEmission = new Color(5f, 3.7f, 2.3f, 1f);

    private static readonly int EmissionId =
        Shader.PropertyToID("_NightEmissionColor");

    private readonly List<(Renderer renderer, int materialIndex)> targets = new();
    private MaterialPropertyBlock block;
    private bool? lastState;

    private void Start()
    {
        if (dayNightCycle == null)
            dayNightCycle = FindFirstObjectByType<DayNightCycle>();

        block = new MaterialPropertyBlock();

        foreach (var renderer in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            var materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null && materials[i].HasProperty(EmissionId))
                    targets.Add((renderer, i));
            }
        }

        Update();
    }

    private void Update()
    {
        if (dayNightCycle == null)
            return;

        float time = dayNightCycle.timeOfDay;

        bool isOn = turnOnAt > turnOffAt
            ? time >= turnOnAt || time < turnOffAt
            : time >= turnOnAt && time < turnOffAt;

        if (lastState == isOn)
            return;

        lastState = isOn;
        Color color = isOn ? nightEmission : Color.clear;

        foreach (var (renderer, materialIndex) in targets)
        {
            if (renderer == null)
                continue;

            renderer.GetPropertyBlock(block, materialIndex);
            block.SetColor(EmissionId, color);
            renderer.SetPropertyBlock(block, materialIndex);
        }
    }
}