using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "Menu";
#if !ENABLE_INPUT_SYSTEM
    [SerializeField] private KeyCode fallbackPauseKey = KeyCode.Escape;
#endif

    private bool paused;
    private bool showingSettings;
    private float masterVolume = 1f;
    private bool fullscreen;
    private int qualityIndex;
    private float uiScale = 1f;
    private Behaviour[] cameraBrains;
    private bool[] cameraBrainStates;
    private Animator[] animators;
    private float[] animatorSpeeds;
    private ParticleSystem[] particles;
    private bool[] particleWasPlaying;
    private Transform gameplayCamera;
    private Vector3 cameraPositionAtPause;
    private Quaternion cameraRotationAtPause;
    private bool previousAudioPaused;

    private GUIStyle overlayStyle;
    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle subtitleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle smallStyle;
    private GUIStyle accentStyle;
    private Texture2D overlayTexture;
    private Texture2D panelTexture;
    private Texture2D buttonTexture;
    private Texture2D hoverTexture;

    private void Awake()
    {
        masterVolume = AudioListener.volume;
        fullscreen = Screen.fullScreen;
        qualityIndex = QualitySettings.GetQualityLevel();
        SetPaused(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        bool pressed = false;
#if ENABLE_INPUT_SYSTEM
        pressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        pressed = Input.GetKeyDown(fallbackPauseKey);
#endif
        if (pressed)
        {
            HandleEscape();
        }
    }

    private void LateUpdate()
    {
        if (paused && gameplayCamera != null)
        {
            gameplayCamera.SetPositionAndRotation(cameraPositionAtPause, cameraRotationAtPause);
        }
    }

    private void HandleEscape()
    {
        if (paused)
        {
            if (showingSettings)
                showingSettings = false;
            else
                ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        showingSettings = false;
        SetPaused(true);
    }

    private void ResumeGame()
    {
        showingSettings = false;
        SetPaused(false);
    }

    private void SetPaused(bool value)
    {
        if (paused == value)
            return;

        paused = value;
        if (paused)
        {
            Time.timeScale = 0f;
            previousAudioPaused = AudioListener.pause;
            AudioListener.pause = true;

            gameplayCamera = Camera.main != null ? Camera.main.transform : null;
            if (gameplayCamera != null)
            {
                cameraPositionAtPause = gameplayCamera.position;
                cameraRotationAtPause = gameplayCamera.rotation;
            }

            var behaviours = FindObjectsByType<Behaviour>(FindObjectsSortMode.None);
            var brains = new System.Collections.Generic.List<Behaviour>();
            foreach (var behaviour in behaviours)
            {
                if (behaviour != null && behaviour.GetType().Name == "CinemachineBrain")
                    brains.Add(behaviour);
            }
            cameraBrains = brains.ToArray();
            cameraBrainStates = new bool[cameraBrains.Length];
            for (int i = 0; i < cameraBrains.Length; i++)
            {
                cameraBrainStates[i] = cameraBrains[i].enabled;
                cameraBrains[i].enabled = false;
            }

            animators = FindObjectsByType<Animator>(FindObjectsSortMode.None);
            animatorSpeeds = new float[animators.Length];
            for (int i = 0; i < animators.Length; i++)
            {
                animatorSpeeds[i] = animators[i].speed;
                animators[i].speed = 0f;
            }

            particles = FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
            particleWasPlaying = new bool[particles.Length];
            for (int i = 0; i < particles.Length; i++)
            {
                particleWasPlaying[i] = particles[i].isPlaying;
                particles[i].Pause(true);
            }
        }
        else
        {
            if (cameraBrains != null)
                for (int i = 0; i < cameraBrains.Length; i++)
                    if (cameraBrains[i] != null) cameraBrains[i].enabled = cameraBrainStates[i];
            if (animators != null)
                for (int i = 0; i < animators.Length; i++)
                    if (animators[i] != null) animators[i].speed = animatorSpeeds[i];
            if (particles != null)
                for (int i = 0; i < particles.Length; i++)
                    if (particles[i] != null && particleWasPlaying[i]) particles[i].Play(true);

            AudioListener.pause = previousAudioPaused;
            Time.timeScale = 1f;
            gameplayCamera = null;
        }
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    private void OnGUI()
    {
        if (!paused)
            return;

        float width = Screen.width;
        float height = Screen.height;
        float baseHeight = showingSettings ? 540f : 500f;
        uiScale = Mathf.Clamp(Mathf.Min((width - 24f) / 540f, (height - 24f) / baseHeight), 0.35f, 1f);
        EnsureStyles();
        titleStyle.fontSize = Mathf.RoundToInt(54f * uiScale);
        subtitleStyle.fontSize = Mathf.RoundToInt(20f * uiScale);
        buttonStyle.fontSize = Mathf.RoundToInt(19f * uiScale);
        smallStyle.fontSize = Mathf.RoundToInt(13f * uiScale);

        GUI.Box(new Rect(0, 0, width, height), GUIContent.none, overlayStyle);
        float panelWidth = Mathf.Min(540f * uiScale, width - 24f);
        float panelHeight = baseHeight * uiScale;
        Rect panel = new Rect((width - panelWidth) * 0.5f, (height - panelHeight) * 0.5f, panelWidth, panelHeight);
        GUI.Box(panel, GUIContent.none, panelStyle);

        GUI.Label(new Rect(panel.x + 24f * uiScale, panel.y + 28f * uiScale, panel.width - 48f * uiScale, 70f * uiScale),
            showingSettings ? "CONFIGURACIÓN" : "PAUSA", titleStyle);
        GUI.Box(new Rect(panel.x + 90f * uiScale, panel.y + 112f * uiScale, panel.width - 180f * uiScale, 4f * uiScale),
            GUIContent.none, accentStyle);

        if (showingSettings)
            DrawSettings(panel);
        else
            DrawPauseButtons(panel);

        GUI.Label(new Rect(panel.x + 18f * uiScale, panel.yMax - 32f * uiScale, panel.width - 36f * uiScale, 20f * uiScale),
            "Presiona ESC para volver", smallStyle);
    }

    private void DrawPauseButtons(Rect panel)
    {
        float buttonWidth = Mathf.Min(350f * uiScale, panel.width - 48f * uiScale);
        float x = panel.x + (panel.width - buttonWidth) * 0.5f;
        float y = panel.y + 155f * uiScale;
        float buttonHeight = 58f * uiScale;
        float gap = 18f * uiScale;

        if (GUI.Button(new Rect(x, y, buttonWidth, buttonHeight), "CONTINUAR", buttonStyle))
            ResumeGame();

        if (GUI.Button(new Rect(x, y + buttonHeight + gap, buttonWidth, buttonHeight), "CONFIGURACIÓN", buttonStyle))
            showingSettings = true;

        if (GUI.Button(new Rect(x, y + (buttonHeight + gap) * 2f, buttonWidth, buttonHeight), "MENÚ PRINCIPAL", buttonStyle))
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(menuSceneName);
        }
    }

    private void DrawSettings(Rect panel)
    {
        float left = panel.x + 48f * uiScale;
        float right = panel.xMax - 48f * uiScale;
        float y = panel.y + 145f * uiScale;

        GUI.Label(new Rect(left, y, right - left, 30f * uiScale), "Volumen general", subtitleStyle);
        masterVolume = GUI.HorizontalSlider(new Rect(left, y + 42f * uiScale, right - left, 24f * uiScale), masterVolume, 0f, 1f);
        AudioListener.volume = masterVolume;
        GUI.Label(new Rect(left, y + 66f * uiScale, right - left, 22f * uiScale),
            Mathf.RoundToInt(masterVolume * 100f) + "%", smallStyle);

        bool newFullscreen = GUI.Toggle(new Rect(left, y + 100f * uiScale, right - left, 32f * uiScale),
            fullscreen, "Pantalla completa", subtitleStyle);
        if (newFullscreen != fullscreen)
        {
            fullscreen = newFullscreen;
            Screen.fullScreen = fullscreen;
        }

        string[] qualityNames = QualitySettings.names;
        if (qualityNames.Length > 0 && GUI.Button(
            new Rect(left, y + 148f * uiScale, right - left, 46f * uiScale),
            "Calidad: " + qualityNames[qualityIndex], buttonStyle))
        {
            qualityIndex = (qualityIndex + 1) % qualityNames.Length;
            QualitySettings.SetQualityLevel(qualityIndex, true);
        }

        if (GUI.Button(new Rect(left, y + 216f * uiScale, right - left, 54f * uiScale), "VOLVER", buttonStyle))
            showingSettings = false;
    }

    private void EnsureStyles()
    {
        if (overlayStyle != null)
            return;

        overlayTexture = MakeTexture(new Color(0.015f, 0.025f, 0.05f, 0.78f));
        panelTexture = MakeTexture(new Color(0.075f, 0.105f, 0.18f, 0.98f));
        buttonTexture = MakeTexture(new Color(0.11f, 0.36f, 0.58f));
        hoverTexture = MakeTexture(new Color(0.16f, 0.53f, 0.72f));

        overlayStyle = new GUIStyle(GUI.skin.box);
        overlayStyle.normal.background = overlayTexture;
        overlayStyle.border = new RectOffset(0, 0, 0, 0);

        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = panelTexture;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        subtitleStyle = new GUIStyle(GUI.skin.label);
        subtitleStyle.alignment = TextAnchor.MiddleCenter;
        subtitleStyle.normal.textColor = new Color(0.77f, 0.87f, 0.97f);

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.alignment = TextAnchor.MiddleCenter;
        buttonStyle.normal.background = buttonTexture;
        buttonStyle.hover.background = hoverTexture;
        buttonStyle.active.background = hoverTexture;
        buttonStyle.normal.textColor = Color.white;
        buttonStyle.hover.textColor = Color.white;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.alignment = TextAnchor.MiddleCenter;
        smallStyle.normal.textColor = new Color(0.62f, 0.73f, 0.85f);

        accentStyle = new GUIStyle(GUI.skin.box);
        accentStyle.normal.background = buttonTexture;
    }

    private Texture2D MakeTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.hideFlags = HideFlags.HideAndDontSave;
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !paused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDestroy()
    {
        if (paused)
            SetPaused(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (overlayTexture != null) Destroy(overlayTexture);
        if (panelTexture != null) Destroy(panelTexture);
        if (buttonTexture != null) Destroy(buttonTexture);
        if (hoverTexture != null) Destroy(hoverTexture);
    }
}
