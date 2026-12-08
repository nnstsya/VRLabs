using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsForm : MonoBehaviour
{
    public InputField operatorName;
    public InputField operatorId;
    public Toggle hintsToggle;
    public Toggle soundToggle;
    public Slider volumeSlider;
    public Slider brightnessSlider;
    public Text volumeValue;
    public Text brightnessValue;
    public Text status;
    public Light[] lamps;
    public GameObject hint;

    float[] baseIntensity;

    void Start()
    {
        baseIntensity = new float[lamps.Length];
        for (int i = 0; i < lamps.Length; i++)
        {
            baseIntensity[i] = lamps[i].intensity;
        }

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        brightnessSlider.onValueChanged.AddListener(OnBrightnessChanged);
        hintsToggle.onValueChanged.AddListener(OnHintsChanged);
        soundToggle.onValueChanged.AddListener(OnSoundChanged);

        Load();
        status.text = "";
    }

    void OnVolumeChanged(float value)
    {
        volumeValue.text = Mathf.RoundToInt(value * 100f) + "%";
        AudioListener.volume = soundToggle.isOn ? value : 0f;
    }

    void OnBrightnessChanged(float value)
    {
        brightnessValue.text = Mathf.RoundToInt(value * 100f) + "%";
        for (int i = 0; i < lamps.Length; i++)
        {
            lamps[i].intensity = baseIntensity[i] * value;
        }
    }

    void OnHintsChanged(bool value)
    {
        if (hint != null)
        {
            hint.SetActive(value);
        }
    }

    void OnSoundChanged(bool value)
    {
        volumeSlider.interactable = value;
        OnVolumeChanged(volumeSlider.value);
    }

    public void Save()
    {
        if (operatorName.text.Trim() == "")
        {
            status.text = "Вкажіть ім'я оператора";
            status.color = new Color(1f, 0.45f, 0.4f);
            return;
        }
        if (operatorId.text.Trim() == "")
        {
            status.text = "Вкажіть табельний номер";
            status.color = new Color(1f, 0.45f, 0.4f);
            return;
        }

        PlayerPrefs.SetString("operator_name", operatorName.text.Trim());
        PlayerPrefs.SetString("operator_id", operatorId.text.Trim());
        PlayerPrefs.SetInt("hints", hintsToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("sound", soundToggle.isOn ? 1 : 0);
        PlayerPrefs.SetFloat("volume", volumeSlider.value);
        PlayerPrefs.SetFloat("brightness", brightnessSlider.value);
        PlayerPrefs.Save();

        status.text = "Збережено о " + DateTime.Now.ToString("HH:mm:ss");
        status.color = new Color(0.5f, 0.9f, 0.55f);
        Debug.Log("Налаштування збережено: " + operatorName.text + ", номер " + operatorId.text);
    }

    public void ResetValues()
    {
        operatorName.text = "";
        operatorId.text = "";
        hintsToggle.isOn = true;
        soundToggle.isOn = true;
        volumeSlider.value = 0.7f;
        brightnessSlider.value = 1f;
        OnVolumeChanged(volumeSlider.value);
        OnBrightnessChanged(brightnessSlider.value);

        PlayerPrefs.DeleteKey("operator_name");
        PlayerPrefs.DeleteKey("operator_id");
        PlayerPrefs.DeleteKey("hints");
        PlayerPrefs.DeleteKey("sound");
        PlayerPrefs.DeleteKey("volume");
        PlayerPrefs.DeleteKey("brightness");

        status.text = "Значення скинуто";
        status.color = Color.white;
        Debug.Log("Налаштування скинуто");
    }

    void Load()
    {
        operatorName.text = PlayerPrefs.GetString("operator_name", "");
        operatorId.text = PlayerPrefs.GetString("operator_id", "");
        hintsToggle.isOn = PlayerPrefs.GetInt("hints", 1) == 1;
        soundToggle.isOn = PlayerPrefs.GetInt("sound", 1) == 1;
        volumeSlider.value = PlayerPrefs.GetFloat("volume", 0.7f);
        brightnessSlider.value = PlayerPrefs.GetFloat("brightness", 1f);
        OnVolumeChanged(volumeSlider.value);
        OnBrightnessChanged(brightnessSlider.value);
        OnHintsChanged(hintsToggle.isOn);
        OnSoundChanged(soundToggle.isOn);
    }
}
