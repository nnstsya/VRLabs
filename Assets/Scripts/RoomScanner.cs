using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.UI;

public class RoomScanner : MonoBehaviour
{
    public Text summaryText;
    public Toggle planesToggle;
    public Material floorMaterial;
    public Material wallMaterial;
    public Material tableMaterial;
    public Material otherMaterial;

    public float startDelay = 1.5f;

    List<GameObject> visuals = new List<GameObject>();
    List<Transform> labels = new List<Transform>();
    Transform head;
    Font font;
    string source = "";

    IEnumerator Start()
    {
        head = Camera.main.transform;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        summaryText.text = "Очікування даних про приміщення...";
        planesToggle.onValueChanged.AddListener(ShowPlanes);
        MRUK.Instance.RegisterSceneLoadedCallback(OnSceneLoaded);
        yield return new WaitUntil(() => OVRManager.isHmdPresent);
        yield return new WaitForSeconds(startDelay);
        LoadRoom();
    }

    async void LoadRoom()
    {
        source = "дані пристрою";
        MRUK.LoadDeviceResult result = await MRUK.Instance.LoadSceneFromDevice(false);
        Debug.Log("Завантаження сцени з пристрою: " + result);
        if (result == MRUK.LoadDeviceResult.Success)
        {
            return;
        }
        source = "резервна кімната (префаб)";
        GameObject[] rooms = MRUK.Instance.SceneSettings.RoomPrefabs;
        if (rooms.Length > 0)
        {
            await MRUK.Instance.LoadSceneFromPrefab(rooms[0]);
        }
    }

    void OnSceneLoaded()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            summaryText.text = "Дані про приміщення не знайдено";
            return;
        }

        int floors = 0;
        int walls = 0;
        int ceilings = 0;
        int tables = 0;
        Dictionary<string, int> others = new Dictionary<string, int>();

        foreach (MRUKAnchor a in room.Anchors)
        {
            if (a.HasAnyLabel(MRUKAnchor.SceneLabels.FLOOR))
            {
                floors++;
                AddVisual(a, floorMaterial, "Підлога");
            }
            else if (a.HasAnyLabel(MRUKAnchor.SceneLabels.WALL_FACE))
            {
                walls++;
                AddVisual(a, wallMaterial, "Стіна " + walls);
            }
            else if (a.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE))
            {
                tables++;
                AddVisual(a, tableMaterial, "Стіл");
            }
            else if (a.HasAnyLabel(MRUKAnchor.SceneLabels.CEILING))
            {
                ceilings++;
            }
            else
            {
                string title = Translate(a.Label);
                others[title] = others.ContainsKey(title) ? others[title] + 1 : 1;
                if (title != a.Label.ToString())
                {
                    AddVisual(a, otherMaterial, title);
                }
            }
        }

        string text = "Джерело: " + source + ",  об'єктів: " + room.Anchors.Count;
        text += "\nПідлога: " + floors + ",  стіни: " + walls + ",  стеля: " + ceilings;
        text += "\nСтіл: " + tables;
        if (others.Count > 0)
        {
            List<string> parts = new List<string>();
            foreach (var pair in others)
            {
                parts.Add(pair.Key + " " + pair.Value);
            }
            text += "\nІнші: " + string.Join(", ", parts);
        }
        summaryText.text = text;
        Debug.Log("Сцена приміщення: " + text.Replace("\n", "; "));
        ShowPlanes(planesToggle.isOn);
    }

    static string Translate(MRUKAnchor.SceneLabels label)
    {
        switch (label)
        {
            case MRUKAnchor.SceneLabels.BED: return "ліжко";
            case MRUKAnchor.SceneLabels.COUCH: return "диван";
            case MRUKAnchor.SceneLabels.STORAGE: return "шафа";
            case MRUKAnchor.SceneLabels.LAMP: return "лампа";
            case MRUKAnchor.SceneLabels.WINDOW_FRAME: return "вікно";
            case MRUKAnchor.SceneLabels.DOOR_FRAME: return "двері";
            case MRUKAnchor.SceneLabels.SCREEN: return "екран";
            case MRUKAnchor.SceneLabels.PLANT: return "рослина";
            case MRUKAnchor.SceneLabels.WALL_ART: return "картина";
        }
        return label.ToString();
    }

    void AddVisual(MRUKAnchor a, Material material, string title)
    {
        GameObject v;
        if (a.VolumeBounds.HasValue)
        {
            Bounds b = a.VolumeBounds.Value;
            v = GameObject.CreatePrimitive(PrimitiveType.Cube);
            v.transform.SetParent(a.transform, false);
            v.transform.localPosition = b.center;
            v.transform.localScale = b.size;
        }
        else if (a.PlaneRect.HasValue)
        {
            Rect r = a.PlaneRect.Value;
            v = GameObject.CreatePrimitive(PrimitiveType.Quad);
            v.transform.SetParent(a.transform, false);
            v.transform.localPosition = new Vector3(r.center.x, r.center.y, 0f);
            v.transform.localScale = new Vector3(r.width, r.height, 1f);
        }
        else
        {
            return;
        }

        v.name = "Visual_" + title;
        Destroy(v.GetComponent<Collider>());
        v.GetComponent<Renderer>().sharedMaterial = material;
        visuals.Add(v);

        Vector3 pos = v.transform.position;
        if (a.VolumeBounds.HasValue)
        {
            pos = a.transform.position + Vector3.up * 0.12f;
        }
        else if (a.HasAnyLabel(MRUKAnchor.SceneLabels.FLOOR))
        {
            pos += Vector3.up * 0.05f;
        }
        labels.Add(MakeLabel(title, pos, material.color));
    }

    Transform MakeLabel(string title, Vector3 pos, Color color)
    {
        GameObject go = new GameObject("Label_" + title, typeof(RectTransform), typeof(Canvas));
        go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400f, 70f);
        rt.localScale = Vector3.one * 0.002f;
        rt.position = pos;

        GameObject textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(go.transform, false);
        RectTransform trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.sizeDelta = Vector2.zero;
        Text t = textGo.AddComponent<Text>();
        t.font = font;
        t.text = title;
        t.fontSize = 48;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = new Color(color.r, color.g, color.b, 1f);
        t.raycastTarget = false;
        return go.transform;
    }

    void Update()
    {
        foreach (Transform label in labels)
        {
            if (label.gameObject.activeSelf)
            {
                label.rotation = Quaternion.LookRotation(label.position - head.position);
            }
        }
    }

    public void ShowPlanes(bool on)
    {
        foreach (GameObject v in visuals)
        {
            v.SetActive(on);
        }
        foreach (Transform label in labels)
        {
            label.gameObject.SetActive(on);
        }
    }
}
