using UnityEngine;
using UnityEngine.UI;

public class SensorDashboard : MonoBehaviour
{
    public ApiClient api;
    public NetworkStatus status;
    public Text workshopText;
    public Text updatedText;
    public Text reportsText;
    public Text[] nameTexts;
    public Text[] valueTexts;
    public Text[] rangeTexts;
    public Text[] stateTexts;
    public Button refreshButton;
    public Toggle autoToggle;
    public float interval = 5f;
    public Color normalColor = new Color(0.25f, 0.75f, 0.35f);
    public Color warningColor = new Color(0.95f, 0.45f, 0.2f);

    float timer;
    bool busy;

    void Start()
    {
        refreshButton.onClick.AddListener(Refresh);
        status.SetIdle("Очікування даних");
        Refresh();
    }

    void Update()
    {
        if (!autoToggle.isOn)
        {
            return;
        }
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Refresh();
        }
    }

    public void Refresh()
    {
        if (busy)
        {
            return;
        }
        busy = true;
        timer = interval;
        status.SetLoading("Завантаження даних з сервера...");
        StartCoroutine(api.Get("/api/sensors", OnData, OnError));
    }

    void OnData(string json)
    {
        busy = false;
        SensorResponse data = null;
        try
        {
            data = JsonUtility.FromJson<SensorResponse>(json);
        }
        catch (System.Exception)
        {
        }
        if (data == null || data.sensors == null)
        {
            OnError("неправильний формат JSON");
            return;
        }

        workshopText.text = data.workshop;
        updatedText.text = "Оновлено: " + data.time;
        for (int i = 0; i < nameTexts.Length; i++)
        {
            bool has = i < data.sensors.Length;
            nameTexts[i].gameObject.SetActive(has);
            valueTexts[i].gameObject.SetActive(has);
            rangeTexts[i].gameObject.SetActive(has);
            stateTexts[i].gameObject.SetActive(has);
            if (has)
            {
                ShowSensor(i, data.sensors[i]);
            }
        }

        reportsText.text = "Звітів інструктажу на сервері: " + data.reports_received;
        if (data.last_report != "")
        {
            reportsText.text += "\nОстанній: " + data.last_report;
        }
        status.SetSuccess("Дані отримано, датчиків: " + data.sensors.Length);
    }

    void ShowSensor(int i, SensorReading s)
    {
        bool ok = s.value >= s.min && s.value <= s.max;
        nameTexts[i].text = s.name;
        valueTexts[i].text = s.value + " " + s.unit;
        rangeTexts[i].text = s.min + " - " + s.max;
        stateTexts[i].text = ok ? "норма" : "увага";
        stateTexts[i].color = ok ? normalColor : warningColor;
        valueTexts[i].color = ok ? Color.white : warningColor;
    }

    void OnError(string error)
    {
        busy = false;
        status.SetError(error);
    }
}
