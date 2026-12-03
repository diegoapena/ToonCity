using UnityEngine;

public class DayNightHUD : MonoBehaviour
{
    [SerializeField] private DayNightCycle cycle;
    private GUIStyle panel;
    private GUIStyle clockStyle;
    private GUIStyle phaseStyle;
    private Texture2D panelTexture;

    private void Awake()
    {
        if (cycle == null) cycle = FindFirstObjectByType<DayNightCycle>();
    }

    private void OnGUI()
    {
        if (cycle == null) return;
        EnsureStyles();
        float scale = Mathf.Clamp(Screen.height / 900f, 0.65f, 1.15f);
        float width = 238f * scale;
        float height = 76f * scale;
        var rect = new Rect(Screen.width - width - 22f * scale, 20f * scale, width, height);
        GUI.Box(rect, GUIContent.none, panel);

        float dayTime = Mathf.Repeat(cycle.timeOfDay, 1f) * 24f;
        int hour = Mathf.FloorToInt(dayTime);
        int minute = Mathf.FloorToInt((dayTime - hour) * 60f);
        GUI.Label(new Rect(rect.x + 18f * scale, rect.y + 6f * scale, rect.width - 36f * scale, 36f * scale),
            string.Format("{0:00}:{1:00}", hour, minute), clockStyle);
        GUI.Label(new Rect(rect.x + 18f * scale, rect.y + 43f * scale, rect.width - 36f * scale, 23f * scale),
            GetPhase(cycle.timeOfDay), phaseStyle);
    }

    private static string GetPhase(float t)
    {
        if (t >= 0.20f && t < 0.30f) return "AMANECER";
        if (t >= 0.30f && t < 0.68f) return "DÍA";
        if (t >= 0.68f && t < 0.86f) return "ATARDECER";
        return "NOCHE";
    }

    private void EnsureStyles()
    {
        if (panel != null) return;
        panelTexture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        panelTexture.SetPixel(0, 0, new Color(0.025f, 0.045f, 0.08f, 0.82f));
        panelTexture.Apply();
        panel = new GUIStyle(GUI.skin.box);
        panel.normal.background = panelTexture;
        panel.border = new RectOffset(0, 0, 0, 0);
        clockStyle = new GUIStyle(GUI.skin.label) { fontSize = 27, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        clockStyle.normal.textColor = Color.white;
        phaseStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        phaseStyle.normal.textColor = new Color(0.52f, 0.84f, 1f);
    }

    private void OnDestroy()
    {
        if (panelTexture != null) Destroy(panelTexture);
    }
}
