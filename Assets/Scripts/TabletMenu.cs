using UnityEngine;

public class TabletMenu : MonoBehaviour
{
    public GameObject tablet;
    public Transform head;
    public float distance = 0.6f;
    public float height = -0.15f;
    public float tilt = 15f;

    void Start()
    {
        tablet.SetActive(false);
    }

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Start) || Input.GetKeyDown(KeyCode.M))
        {
            Toggle();
        }
    }

    public void Toggle()
    {
        if (tablet.activeSelf)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void Open()
    {
        Vector3 forward = head.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f)
        {
            forward = Vector3.forward;
        }
        forward.Normalize();

        tablet.transform.position = head.position + forward * distance + Vector3.up * height;
        tablet.transform.rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(tilt, 0f, 0f);
        tablet.SetActive(true);
    }

    public void Close()
    {
        tablet.SetActive(false);
    }
}
