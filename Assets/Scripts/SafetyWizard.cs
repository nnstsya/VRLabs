using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class WizardQuestion
{
    public string text;
    public string[] options;
    public int correct;
}

public class SafetyWizard : MonoBehaviour
{
    enum State
    {
        Intro,
        Answering,
        Checked,
        Result
    }

    public Text stepText;
    public Text titleText;
    public Text bodyText;
    public Text feedbackText;
    public Button[] optionButtons;
    public Button nextButton;
    public Text nextButtonText;
    public WizardQuestion[] questions;
    public UnityEvent onFinished;

    public Color normalColor = new Color(0.25f, 0.28f, 0.33f);
    public Color selectedColor = new Color(0.2f, 0.5f, 0.85f);
    public Color correctColor = new Color(0.2f, 0.65f, 0.3f);
    public Color wrongColor = new Color(0.75f, 0.25f, 0.2f);

    State state;
    int index;
    int selected;
    int correctCount;
    int mistakes;
    float startTime;
    List<int> mistakeQuestions = new List<int>();

    public int CorrectCount
    {
        get { return correctCount; }
    }

    public int Mistakes
    {
        get { return mistakes; }
    }

    public int[] MistakeQuestions
    {
        get { return mistakeQuestions.ToArray(); }
    }

    public float Duration { get; private set; }
    public bool Passed { get; private set; }
    public bool Finished { get; private set; }

    void Start()
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int n = i;
            optionButtons[i].onClick.AddListener(() => SelectOption(n));
        }
        nextButton.onClick.AddListener(Next);
        ShowIntro();
    }

    void ShowIntro()
    {
        state = State.Intro;
        stepText.text = "Інструктаж";
        titleText.text = "Інструктаж з охорони праці";
        bodyText.text = "Перед роботою в цеху дайте відповідь на " + questions.Length + " запитання.\nДля допуску потрібно не більше однієї помилки.";
        feedbackText.text = "";
        SetOptionsVisible(false);
        nextButtonText.text = "Почати";
        nextButton.interactable = true;
    }

    void ShowQuestion()
    {
        state = State.Answering;
        selected = -1;
        WizardQuestion q = questions[index];

        stepText.text = "Питання " + (index + 1) + " з " + questions.Length;
        titleText.text = "Питання " + (index + 1);
        bodyText.text = q.text;
        feedbackText.text = "";

        SetOptionsVisible(true);
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].GetComponentInChildren<Text>().text = q.options[i];
            optionButtons[i].image.color = normalColor;
            optionButtons[i].interactable = true;
        }

        nextButtonText.text = "Перевірити";
        nextButton.interactable = false;
    }

    void SelectOption(int n)
    {
        if (state != State.Answering)
        {
            return;
        }

        selected = n;
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].image.color = i == n ? selectedColor : normalColor;
        }
        nextButton.interactable = true;
    }

    public void Next()
    {
        if (state == State.Intro)
        {
            index = 0;
            correctCount = 0;
            mistakes = 0;
            mistakeQuestions.Clear();
            Finished = false;
            startTime = Time.time;
            ShowQuestion();
        }
        else if (state == State.Answering)
        {
            Check();
        }
        else if (state == State.Checked)
        {
            index++;
            if (index < questions.Length)
            {
                ShowQuestion();
            }
            else
            {
                ShowResult();
            }
        }
        else
        {
            ShowIntro();
        }
    }

    void Check()
    {
        state = State.Checked;
        WizardQuestion q = questions[index];
        bool ok = selected == q.correct;

        if (ok)
        {
            correctCount++;
            feedbackText.text = "Правильно!";
            feedbackText.color = correctColor;
        }
        else
        {
            mistakes++;
            mistakeQuestions.Add(index + 1);
            feedbackText.text = "Неправильно. Правильна відповідь виділена зеленим.";
            feedbackText.color = wrongColor;
            optionButtons[selected].image.color = wrongColor;
        }

        optionButtons[q.correct].image.color = correctColor;
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].interactable = false;
        }

        nextButtonText.text = index == questions.Length - 1 ? "Завершити" : "Далі";
        Debug.Log("Питання " + (index + 1) + ": " + (ok ? "правильно" : "помилка"));
    }

    void ShowResult()
    {
        state = State.Result;
        Duration = Time.time - startTime;
        Passed = mistakes <= 1;
        Finished = true;

        stepText.text = "Результат";
        titleText.text = Passed ? "Допущено до роботи" : "Не допущено до роботи";
        titleText.color = Passed ? correctColor : wrongColor;
        bodyText.text = "Правильних відповідей: " + correctCount + " з " + questions.Length
            + "\nПомилок: " + mistakes
            + "\nЧас проходження: " + Duration.ToString("F1") + " с";
        feedbackText.text = "";
        SetOptionsVisible(false);
        nextButtonText.text = "Пройти знову";

        PlayerPrefs.SetInt("wizard_correct", correctCount);
        PlayerPrefs.SetInt("wizard_mistakes", mistakes);
        PlayerPrefs.SetFloat("wizard_time", Duration);
        PlayerPrefs.SetInt("wizard_passed", Passed ? 1 : 0);
        PlayerPrefs.Save();
        onFinished.Invoke();
        Debug.Log("Інструктаж завершено: " + correctCount + "/" + questions.Length + ", помилок " + mistakes + ", час " + Duration.ToString("F1") + " с");
    }

    void SetOptionsVisible(bool visible)
    {
        foreach (Button b in optionButtons)
        {
            b.gameObject.SetActive(visible);
        }
        if (!visible)
        {
            titleText.color = Color.white;
        }
    }
}
