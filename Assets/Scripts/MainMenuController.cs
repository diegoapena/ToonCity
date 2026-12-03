using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "ToonCity";

    private bool showingSettings;
    private float masterVolume = 1f;
    private bool fullscreen;
    private int qualityIndex;
    private GUIStyle backdropStyle;
    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle subtitleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle smallStyle;
    private GUIStyle accentStyle;
    private Texture2D backdropTexture;
    private Texture2D panelTexture;
    private Texture2D buttonTexture;
    private Texture2D hoverTexture;
    private float uiScale = 1f;

    private void Awake()
    {
        masterVolume = AudioListener.volume;
        fullscreen = Screen.fullScreen;
        qualityIndex = QualitySettings.GetQualityLevel();

        if (Camera.main == null)
        {
            GameObject cameraObject = new GameObject("Menu Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.035f, 0.055f, 0.11f);
            cameraObject.AddComponent<AudioListener>();
        }
    }

    private void OnGUI()
    {
        float width = Screen.width;
        float height = Screen.height;
        float basePanelHeight = showingSettings ? 590f : 650f;
        uiScale = Mathf.Clamp(Mathf.Min((width - 24f) / 560f, (height - 24f) / basePanelHeight), 0.35f, 1f);
        EnsureStyles();
        titleStyle.fontSize = Mathf.RoundToInt(60f * uiScale);
        subtitleStyle.fontSize = Mathf.RoundToInt(21f * uiScale);
        buttonStyle.fontSize = Mathf.RoundToInt(20f * uiScale);
        smallStyle.fontSize = Mathf.RoundToInt(14f * uiScale);
        GUI.Box(new Rect(0, 0, width, height), GUIContent.none, backdropStyle);

        float panelWidth = Mathf.Min(560f * uiScale, width - 24f);
        float panelHeight = basePanelHeight * uiScale;
        Rect panel = new Rect((width - panelWidth) * 0.5f, (height - panelHeight) * 0.5f, panelWidth, panelHeight);
        GUI.Box(panel, GUIContent.none, panelStyle);

        GUI.Label(new Rect(panel.x + 24f * uiScale, panel.y + 30f * uiScale, panel.width - 48f * uiScale, 76f * uiScale), "TOON CITY", titleStyle);
        GUI.Label(new Rect(panel.x + 28f * uiScale, panel.y + 106f * uiScale, panel.width - 56f * uiScale, 38f * uiScale),
            showingSettings ? "CONFIGURACIÓN" : "Una ciudad que cambia con la luz", subtitleStyle);
        GUI.Box(new Rect(panel.x + 92f * uiScale, panel.y + 160f * uiScale, panel.width - 184f * uiScale, 4f * uiScale), GUIContent.none, AccentStyle());

        if (showingSettings)
            DrawSettings(panel);
        else
            DrawMainButtons(panel);

        GUI.Label(new Rect(panel.x + 18f * uiScale, panel.yMax - 34f * uiScale, panel.width - 36f * uiScale, 20f * uiScale), "EXPLORA • DESCUBRE • DISFRUTA", smallStyle);
    }

    private void DrawMainButtons(Rect panel)
    {
        float buttonWidth = Mathf.Min(360f * uiScale, panel.width - 48f * uiScale);
        float x = panel.x + (panel.width - buttonWidth) * 0.5f;
        float y = panel.y + 205f * uiScale;
        float gap = 20f * uiScale;
        float buttonHeight = 64f * uiScale;

        if (GUI.Button(new Rect(x, y, buttonWidth, buttonHeight), "JUGAR", buttonStyle))
            SceneManager.LoadScene(gameSceneName);

        if (GUI.Button(new Rect(x, y + buttonHeight + gap, buttonWidth, buttonHeight), "CONFIGURACIÓN", buttonStyle))
            showingSettings = true;

        if (GUI.Button(new Rect(x, y + (buttonHeight + gap) * 2f, buttonWidth, buttonHeight), "SALIR", buttonStyle))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    private void DrawSettings(Rect panel)
    {
        float left = panel.x + 48f * uiScale;
        float right = panel.xMax - 48f * uiScale;
        float y = panel.y + 202f * uiScale;

        GUI.Label(new Rect(left, y, right - left, 30f * uiScale), "Volumen general", subtitleStyle);
        masterVolume = GUI.HorizontalSlider(new Rect(left, y + 44f * uiScale, right - left, 24f * uiScale), masterVolume, 0f, 1f);
        AudioListener.volume = masterVolume;
        GUI.Label(new Rect(left, y + 70f * uiScale, right - left, 24f * uiScale), Mathf.RoundToInt(masterVolume * 100f) + "%", smallStyle);

        bool newFullscreen = GUI.Toggle(new Rect(left, y + 112f * uiScale, right - left, 34f * uiScale), fullscreen, "Pantalla completa", subtitleStyle);
        if (newFullscreen != fullscreen)
        {
            fullscreen = newFullscreen;
            Screen.fullScreen = fullscreen;
        }

        string[] qualityNames = QualitySettings.names;
        if (qualityNames.Length > 0)
        {
            if (GUI.Button(new Rect(left, y + 166f * uiScale, right - left, 48f * uiScale), "Calidad: " + qualityNames[qualityIndex], buttonStyle))
            {
                qualityIndex = (qualityIndex + 1) % qualityNames.Length;
                QualitySettings.SetQualityLevel(qualityIndex, true);
            }
        }

        if (GUI.Button(new Rect(left, y + 250f * uiScale, right - left, 58f * uiScale), "VOLVER", buttonStyle))
            showingSettings = false;
    }

    private void EnsureStyles()
    {
        if (backdropStyle != null)
            return;

        backdropTexture = MakeTexture(new Color(0.025f, 0.04f, 0.085f));
        panelTexture = MakeTexture(new Color(0.075f, 0.105f, 0.18f));
        buttonTexture = MakeTexture(new Color(0.11f, 0.36f, 0.58f));
        hoverTexture = MakeTexture(new Color(0.16f, 0.53f, 0.72f));

        backdropStyle = new GUIStyle(GUI.skin.box);
        backdropStyle.normal.background = backdropTexture;
        backdropStyle.border = new RectOffset(0, 0, 0, 0);

        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = panelTexture;
        panelStyle.border = new RectOffset(4, 4, 4, 4);

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = Mathf.RoundToInt(60f * uiScale);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = new Color(0.94f, 0.97f, 1f);

        subtitleStyle = new GUIStyle(GUI.skin.label);
        subtitleStyle.fontSize = Mathf.RoundToInt(21f * uiScale);
        subtitleStyle.alignment = TextAnchor.MiddleCenter;
        subtitleStyle.normal.textColor = new Color(0.72f, 0.84f, 0.96f);

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = Mathf.RoundToInt(20f * uiScale);
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.alignment = TextAnchor.MiddleCenter;
        buttonStyle.normal.background = buttonTexture;
        buttonStyle.hover.background = hoverTexture;
        buttonStyle.active.background = hoverTexture;
        buttonStyle.normal.textColor = Color.white;
        buttonStyle.hover.textColor = Color.white;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = Mathf.RoundToInt(14f * uiScale);
        smallStyle.alignment = TextAnchor.MiddleCenter;
        smallStyle.normal.textColor = new Color(0.57f, 0.69f, 0.82f);

        accentStyle = new GUIStyle(GUI.skin.box);
        accentStyle.normal.background = buttonTexture;
    }

    private GUIStyle AccentStyle()
    {
        return accentStyle;
    }

    private Texture2D MakeTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.hideFlags = HideFlags.HideAndDontSave;
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private void OnDestroy()
    {
        if (backdropTexture != null) Destroy(backdropTexture);
        if (panelTexture != null) Destroy(panelTexture);
        if (buttonTexture != null) Destroy(buttonTexture);
        if (hoverTexture != null) Destroy(hoverTexture);
    }
}
