using UnityEngine;
using UnityEngine.UI;

public class PassthroughSwitch : MonoBehaviour
{
    public OVRPassthroughLayer layer;
    public Camera eyeCamera;
    public Button button;
    public Text buttonText;
    public Color virtualColor = new Color(0.1f, 0.12f, 0.16f, 1f);

    bool on = true;

    void Start()
    {
        button.onClick.AddListener(Toggle);
        Apply();
    }

    public void Toggle()
    {
        on = !on;
        Apply();
    }

    void Apply()
    {
        layer.hidden = !on;
        eyeCamera.clearFlags = CameraClearFlags.SolidColor;
        eyeCamera.backgroundColor = on ? new Color(0f, 0f, 0f, 0f) : virtualColor;
        buttonText.text = on ? "Passthrough: увімкнено" : "Passthrough: вимкнено";
        Debug.Log(buttonText.text);
    }
}
