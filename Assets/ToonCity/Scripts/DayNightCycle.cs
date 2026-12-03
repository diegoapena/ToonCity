using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Referencias")]
    public Light directionalLight;
    public Camera mainCamera;

    [Header("Configuración de Tiempo")]

    [Tooltip("Duración de un ciclo completo de 24h en segundos")]
    public float dayDurationInSeconds = 120f;
    [Range(0f, 1f)]

    [Tooltip("0.0 = Medianoche, 0.25 = Amanecer, 0.5 = Mediodía, 0.75 = Atardecer")]
    public float timeOfDay = 0.35f;

    [Header("1. Color del Fondo del Cielo (Cámara)")]
    public Color daySkyColor = new Color(0.45f, 0.75f, 0.98f);
    public Color sunsetSkyColor = new Color(0.95f, 0.45f, 0.20f);
    public Color nightSkyColor = new Color(0.03f, 0.05f, 0.12f);

    [Header("2. Luz Ambiental / Sombras (Nodo 'Ambient' del Shader)")]
    public Color dayAmbientColor = new Color(0.65f, 0.72f, 0.80f);
    public Color sunsetAmbientColor = new Color(0.55f, 0.35f, 0.35f);
    public Color nightAmbientColor = new Color(0.06f, 0.08f, 0.16f);

    [Header("3. Luz Direccional (Nodo 'Main Light' del Shader)")]
    public Color dayLightColor = new Color(1f, 0.96f, 0.88f);
    public Color sunsetLightColor = new Color(1f, 0.48f, 0.15f);
    public Color nightLightColor = new Color(0.15f, 0.25f, 0.45f);

    [Header("Intensidades de Luz Direccional")]
    public float dayIntensity = 1.2f;
    public float sunsetIntensity = 0.8f;
    public float nightIntensity = 0.05f; // Muy baja o 0 para oscuridad total

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Asegurar que la cámara use color sólido en lugar de Skybox
        if (mainCamera != null)
            mainCamera.clearFlags = CameraClearFlags.SolidColor;

        // Asegurar que la luz ambiental responda a RenderSettings.ambientLight
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
    }

    void Update()
    {
        if (directionalLight == null) return;

        timeOfDay += Time.deltaTime / dayDurationInSeconds;
        if (timeOfDay >= 1f) timeOfDay -= 1f;

        UpdateLighting();
    }

    void OnValidate()
    {
        if (directionalLight != null)
            UpdateLighting();
    }

    void UpdateLighting()
    {
        // Rotar el sol
        float sunAngle = (timeOfDay * 360f) - 90f;
        directionalLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

        Color currentSky;
        Color currentAmbient;
        Color currentLightColor;
        float currentIntensity;

        if (timeOfDay >= 0.20f && timeOfDay < 0.30f)
        {
            // AMANECER (Noche -> Día pasando por tonos cálidos)
            float t = Mathf.InverseLerp(0.20f, 0.30f, timeOfDay);
            currentSky = Color.Lerp(nightSkyColor, daySkyColor, t);
            currentAmbient = Color.Lerp(nightAmbientColor, dayAmbientColor, t);
            currentLightColor = Color.Lerp(nightLightColor, dayLightColor, t);
            currentIntensity = Mathf.Lerp(nightIntensity, dayIntensity, t);
        }
        else if (timeOfDay >= 0.30f && timeOfDay < 0.68f)
        {
            // DÍA PLENO
            currentSky = daySkyColor;
            currentAmbient = dayAmbientColor;
            currentLightColor = dayLightColor;
            currentIntensity = dayIntensity;
        }
        else if (timeOfDay >= 0.68f && timeOfDay < 0.78f)
        {
            // DÍA -> ATARDECER
            float t = Mathf.InverseLerp(0.68f, 0.78f, timeOfDay);
            currentSky = Color.Lerp(daySkyColor, sunsetSkyColor, t);
            currentAmbient = Color.Lerp(dayAmbientColor, sunsetAmbientColor, t);
            currentLightColor = Color.Lerp(dayLightColor, sunsetLightColor, t);
            currentIntensity = Mathf.Lerp(dayIntensity, sunsetIntensity, t);
        }
        else if (timeOfDay >= 0.78f && timeOfDay < 0.86f)
        {
            // ATARDECER -> NOCHE
            float t = Mathf.InverseLerp(0.78f, 0.86f, timeOfDay);
            currentSky = Color.Lerp(sunsetSkyColor, nightSkyColor, t);
            currentAmbient = Color.Lerp(sunsetAmbientColor, nightAmbientColor, t);
            currentLightColor = Color.Lerp(sunsetLightColor, nightLightColor, t);
            currentIntensity = Mathf.Lerp(sunsetIntensity, nightIntensity, t);
        }
        else
        {
            // NOCHE PLENA (0.86 a 1.0 y 0.0 a 0.20)
            currentSky = nightSkyColor;
            currentAmbient = nightAmbientColor;
            currentLightColor = nightLightColor;
            currentIntensity = nightIntensity;
        }

        // Aplicar al cielo (cámara)
        if (mainCamera != null)
            mainCamera.backgroundColor = currentSky;

        // Aplicar a la luz ambiental global (alimenta el nodo "Ambient" de tu Shader Graph)
        RenderSettings.ambientLight = currentAmbient;

        // Aplicar a la Directional Light (alimenta el nodo "Main Light" de tu Shader Graph)
        directionalLight.color = currentLightColor;
        directionalLight.intensity = currentIntensity;
    }
}