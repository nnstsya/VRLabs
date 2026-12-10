using UnityEngine;
using UnityEngine.UI;

public class ControlPanel : MonoBehaviour
{
    public Toggle hintsToggle;
    public GameObject[] hints;
    public Slider lightSlider;
    public Text lightValue;
    public Light lamp;

    float baseIntensity;

    void Start()
    {
        baseIntensity = lamp.intensity;
        hintsToggle.onValueChanged.AddListener(OnHintsChanged);
        lightSlider.onValueChanged.AddListener(OnLightChanged);
        OnHintsChanged(hintsToggle.isOn);
        OnLightChanged(lightSlider.value);
    }

    void OnHintsChanged(bool value)
    {
        for (int i = 0; i < hints.Length; i++)
        {
            hints[i].SetActive(value);
        }
    }

    void OnLightChanged(float value)
    {
        lamp.intensity = baseIntensity * value;
        lightValue.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}
