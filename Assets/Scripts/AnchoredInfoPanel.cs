using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnchoredInfoPanel : MonoBehaviour
{
    const string Key = "lab6_anchor_uuid";

    public Transform head;
    public Text anchorText;
    public Button moveButton;
    public Button saveButton;
    public Button eraseButton;
    public float distance = 0.8f;

    OVRSpatialAnchor anchor;
    bool busy;
    string restoredId;

    public bool HasSavedAnchor
    {
        get { return PlayerPrefs.HasKey(Key); }
    }

    void Start()
    {
        moveButton.onClick.AddListener(MoveToUser);
        saveButton.onClick.AddListener(SaveAnchor);
        eraseButton.onClick.AddListener(EraseAnchor);

        if (HasSavedAnchor)
        {
            LoadAnchor();
        }
        else
        {
            Show("Якір ще не створено, вікно стоїть біля моделі");
        }
    }

    async void LoadAnchor()
    {
        busy = true;
        Guid uuid = new Guid(PlayerPrefs.GetString(Key));
        Show("Завантаження якоря " + Short(uuid) + "...");

        List<OVRSpatialAnchor.UnboundAnchor> unbound = new List<OVRSpatialAnchor.UnboundAnchor>();
        var result = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(new[] { uuid }, unbound);
        if (!result.Success || unbound.Count == 0)
        {
            Show("Не вдалося завантажити якір " + Short(uuid) + " (" + result.Status + ")");
            busy = false;
            return;
        }

        OVRSpatialAnchor.UnboundAnchor saved = unbound[0];
        bool localized = await saved.LocalizeAsync();
        if (!localized)
        {
            Show("Якір " + Short(uuid) + " не вдалося локалізувати");
            busy = false;
            return;
        }

        Pose pose;
        if (saved.TryGetPose(out pose))
        {
            transform.SetPositionAndRotation(pose.position, pose.rotation);
        }
        anchor = gameObject.AddComponent<OVRSpatialAnchor>();
        saved.BindTo(anchor);
        restoredId = Short(uuid);
        Invoke(nameof(ShowRestored), 0.5f);
        busy = false;
    }

    void ShowRestored()
    {
        Show("Позицію вікна відновлено з якоря " + restoredId + "\nКоординати: " + transform.position.ToString("F2"));
    }

    void MoveToUser()
    {
        if (busy)
        {
            return;
        }
        RemoveComponent();
        Vector3 forward = head.forward;
        forward.y = 0f;
        forward.Normalize();
        transform.position = head.position + forward * distance + Vector3.down * 0.15f;
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        Show("Вікно переміщено, якір ще не збережено");
    }

    async void SaveAnchor()
    {
        if (busy)
        {
            return;
        }
        busy = true;

        if (anchor != null)
        {
            await anchor.EraseAnchorAsync();
            RemoveComponent();
        }

        Show("Створення якоря...");
        anchor = gameObject.AddComponent<OVRSpatialAnchor>();
        bool localized = await anchor.WhenLocalizedAsync();
        if (!localized)
        {
            RemoveComponent();
            Show("Не вдалося створити якір");
            busy = false;
            return;
        }

        var result = await anchor.SaveAnchorAsync();
        if (result.Success)
        {
            PlayerPrefs.SetString(Key, anchor.Uuid.ToString());
            PlayerPrefs.Save();
            Show("Якір " + Short(anchor.Uuid) + " збережено\nКоординати: " + transform.position.ToString("F2"));
        }
        else
        {
            Show("Помилка збереження якоря: " + result.Status);
        }
        busy = false;
    }

    async void EraseAnchor()
    {
        if (busy)
        {
            return;
        }
        busy = true;
        if (anchor != null)
        {
            await anchor.EraseAnchorAsync();
            RemoveComponent();
        }
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
        Show("Якір видалено, після перезапуску вікно стане біля моделі");
        busy = false;
    }

    void RemoveComponent()
    {
        if (anchor != null)
        {
            DestroyImmediate(anchor);
            anchor = null;
        }
    }

    void Show(string text)
    {
        anchorText.text = text;
        Debug.Log("Просторовий якір: " + text.Replace("\n", " "));
    }

    static string Short(Guid uuid)
    {
        return uuid.ToString().Substring(0, 8);
    }
}
