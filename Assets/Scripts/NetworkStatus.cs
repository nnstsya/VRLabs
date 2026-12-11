using UnityEngine;
using UnityEngine.UI;

public class NetworkStatus : MonoBehaviour
{
    public Image dot;
    public Text label;
    public RectTransform spinner;
    public Color idleColor = new Color(0.55f, 0.58f, 0.62f);
    public Color loadingColor = new Color(0.95f, 0.75f, 0.2f);
    public Color successColor = new Color(0.25f, 0.75f, 0.35f);
    public Color errorColor = new Color(0.85f, 0.3f, 0.25f);

    bool loading;

    public void SetIdle(string text)
    {
        Show(text, idleColor, false);
    }

    public void SetLoading(string text)
    {
        Show(text, loadingColor, true);
    }

    public void SetSuccess(string text)
    {
        Show(text, successColor, false);
    }

    public void SetError(string text)
    {
        Show("Помилка: " + text, errorColor, false);
    }

    void Show(string text, Color color, bool isLoading)
    {
        loading = isLoading;
        dot.color = color;
        label.text = text;
        label.color = color;
        spinner.gameObject.SetActive(isLoading);
        dot.gameObject.SetActive(!isLoading);
    }

    void Update()
    {
        if (loading)
        {
            spinner.Rotate(0f, 0f, -360f * Time.deltaTime);
        }
    }
}
