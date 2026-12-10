using Oculus.Interaction;
using UnityEngine;
using UnityEngine.UI;

public class AssemblyNode : MonoBehaviour
{
    public SnapZoneFeedback[] slots;
    public string[] partNames;
    public Rigidbody[] parts;
    public Text statusText;
    public Renderer statusLamp;
    public Color readyColor = new Color(0.2f, 0.8f, 0.3f);
    public Color notReadyColor = new Color(0.8f, 0.5f, 0.1f);

    Vector3[] startPositions;
    Quaternion[] startRotations;
    int lastCount = -1;

    void Start()
    {
        startPositions = new Vector3[parts.Length];
        startRotations = new Quaternion[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            startPositions[i] = parts[i].transform.position;
            startRotations[i] = parts[i].transform.rotation;
        }
    }

    void Update()
    {
        int count = InstalledCount();
        if (count == lastCount)
        {
            return;
        }
        lastCount = count;
        if (count == slots.Length)
        {
            statusText.text = "Вузол зібрано";
            statusText.color = readyColor;
            statusLamp.material.color = readyColor;
            Debug.Log("Вузол зібрано повністю");
        }
        else
        {
            statusText.text = "Встановлено деталей: " + count + " з " + slots.Length;
            statusText.color = Color.white;
            statusLamp.material.color = notReadyColor;
        }
    }

    int InstalledCount()
    {
        int count = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].Count > 0)
            {
                count++;
            }
        }
        return count;
    }

    public void Check()
    {
        string missing = "";
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].Count == 0)
            {
                if (missing != "")
                {
                    missing += ", ";
                }
                missing += partNames[i];
            }
        }
        if (missing == "")
        {
            statusText.text = "Перевірка пройдена: вузол зібрано правильно";
        }
        else
        {
            statusText.text = "Не встановлено: " + missing;
        }
        Debug.Log(statusText.text);
    }

    public void ResetParts()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            SnapInteractor snap = parts[i].GetComponentInChildren<SnapInteractor>();
            snap.enabled = false;
            parts[i].isKinematic = false;
            parts[i].linearVelocity = Vector3.zero;
            parts[i].angularVelocity = Vector3.zero;
            parts[i].transform.position = startPositions[i];
            parts[i].transform.rotation = startRotations[i];
            snap.enabled = true;
        }
        lastCount = -1;
        Debug.Log("Вузол розібрано, деталі повернуто на лоток");
    }
}
