using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ReportSender : MonoBehaviour
{
    public ApiClient api;
    public SafetyWizard wizard;
    public NetworkStatus status;
    public Button retryButton;
    public SensorDashboard dashboard;

    string json;

    void OnEnable()
    {
        wizard.onFinished.AddListener(Send);
    }

    void OnDisable()
    {
        wizard.onFinished.RemoveListener(Send);
    }

    void Start()
    {
        retryButton.onClick.AddListener(Post);
        retryButton.gameObject.SetActive(false);
        status.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!wizard.Finished && status.gameObject.activeSelf)
        {
            status.gameObject.SetActive(false);
            retryButton.gameObject.SetActive(false);
        }
    }

    public void Send()
    {
        DateTime finished = DateTime.Now;
        WizardReport report = new WizardReport();
        report.session_id = Guid.NewGuid().ToString();
        report.operator_id = PlayerPrefs.GetString("operator_id", "");
        report.operator_name = PlayerPrefs.GetString("operator_name", "");
        report.scene = SceneManager.GetActiveScene().name;
        report.started_at = finished.AddSeconds(-wizard.Duration).ToString("yyyy-MM-ddTHH:mm:ss");
        report.finished_at = finished.ToString("yyyy-MM-ddTHH:mm:ss");
        report.duration_sec = Math.Round((double)wizard.Duration, 1);
        report.total = wizard.questions.Length;
        report.correct = wizard.CorrectCount;
        report.mistakes = wizard.Mistakes;
        report.mistake_questions = wizard.MistakeQuestions;
        report.passed = wizard.Passed;

        json = JsonUtility.ToJson(report, true);
        Debug.Log("Звіт для сервера:\n" + json);
        Post();
    }

    void Post()
    {
        status.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(false);
        status.SetLoading("Надсилання звіту на сервер...");
        StartCoroutine(api.Post("/api/reports", json, OnSent, OnFailed));
    }

    void OnSent(string response)
    {
        ReportResponse data = JsonUtility.FromJson<ReportResponse>(response);
        status.SetSuccess("Звіт збережено на сервері, номер " + data.id);
        if (dashboard != null)
        {
            dashboard.Refresh();
        }
    }

    void OnFailed(string error)
    {
        status.SetError("звіт не надіслано, " + error);
        retryButton.gameObject.SetActive(true);
    }
}
