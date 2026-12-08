using UnityEngine;
using UnityEngine.UI;

public class TabletTabs : MonoBehaviour
{
    public GameObject formPanel;
    public GameObject wizardPanel;
    public Image formTab;
    public Image wizardTab;
    public Color activeColor = new Color(0.2f, 0.5f, 0.85f);
    public Color inactiveColor = new Color(0.3f, 0.33f, 0.38f);

    void Start()
    {
        ShowForm();
    }

    public void ShowForm()
    {
        formPanel.SetActive(true);
        wizardPanel.SetActive(false);
        formTab.color = activeColor;
        wizardTab.color = inactiveColor;
    }

    public void ShowWizard()
    {
        formPanel.SetActive(false);
        wizardPanel.SetActive(true);
        formTab.color = inactiveColor;
        wizardTab.color = activeColor;
    }
}
