using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.UI;

public class TablePlacement : MonoBehaviour
{
    public Transform model;
    public AnchoredInfoPanel infoPanel;
    public Text placementText;
    public float panelSide = 0.45f;
    public float panelHeight = 0.3f;

    void Start()
    {
        model.gameObject.SetActive(false);
        placementText.text = "Пошук стола...";
        MRUK.Instance.RegisterSceneLoadedCallback(Place);
    }

    void Place()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        MRUKAnchor table = null;
        if (room != null)
        {
            foreach (MRUKAnchor a in room.Anchors)
            {
                if (a.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE))
                {
                    table = a;
                    break;
                }
            }
        }

        if (table == null)
        {
            placementText.text = "Стіл не знайдено, модель не встановлено";
            return;
        }

        Vector3 top = table.transform.position;
        Vector2 size = Vector2.zero;
        if (table.PlaneRect.HasValue)
        {
            Rect r = table.PlaneRect.Value;
            top = table.transform.TransformPoint(r.center);
            size = r.size;
        }

        Transform head = Camera.main.transform;
        Vector3 toUser = head.position - top;
        toUser.y = 0f;
        if (toUser.sqrMagnitude < 0.001f)
        {
            toUser = Vector3.back;
        }
        toUser.Normalize();

        model.position = top;
        model.rotation = Quaternion.LookRotation(toUser, Vector3.up);
        model.SetParent(table.transform, true);
        model.gameObject.SetActive(true);

        placementText.text = "Модель стоїть на столі " + size.x.ToString("F2") + " x " + size.y.ToString("F2") + " м, висота " + top.y.ToString("F2") + " м";
        Debug.Log("Модель встановлено на стіл, точка " + top.ToString("F2"));

        if (!infoPanel.HasSavedAnchor)
        {
            Vector3 right = Vector3.Cross(Vector3.up, -toUser);
            infoPanel.transform.position = top + right * panelSide + Vector3.up * panelHeight;
            infoPanel.transform.rotation = Quaternion.LookRotation(-toUser, Vector3.up);
        }
    }
}
