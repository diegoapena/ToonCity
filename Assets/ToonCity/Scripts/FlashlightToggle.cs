using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Light))]
public class FlashlightToggle : MonoBehaviour
{
    [SerializeField] private Light flashlight;
    [SerializeField] private bool startsOn = false;

    private void Awake()
    {
        if (flashlight == null)
            flashlight = GetComponent<Light>();

        if (flashlight != null)
            flashlight.enabled = startsOn;
    }

    private void Update()
    {
        bool pressed = false;
#if ENABLE_INPUT_SYSTEM
        pressed = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
#else
        pressed = Input.GetKeyDown(KeyCode.F);
#endif
        if (pressed)
            ToggleFlashlight();
    }

    public void ToggleFlashlight()
    {
        if (flashlight != null)
            flashlight.enabled = !flashlight.enabled;
    }
}
