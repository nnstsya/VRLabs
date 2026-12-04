using System.Collections.Generic;
using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public string detailTag = "Detail";
    public Renderer indicator;
    public Color emptyColor = new Color(0.8f, 0.2f, 0.2f);
    public Color filledColor = new Color(0.2f, 0.8f, 0.3f);

    List<Rigidbody> inside = new List<Rigidbody>();

    public int Count
    {
        get { return inside.Count; }
    }

    void Start()
    {
        UpdateIndicator();
    }

    void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body == null || !body.CompareTag(detailTag) || inside.Contains(body))
        {
            return;
        }

        inside.Add(body);
        Debug.Log(body.name + " потрапив у зону контролю");
        if (Hud.instance != null)
        {
            Hud.instance.ShowMessage(body.name + " у зоні контролю");
        }
        UpdateIndicator();
    }

    void OnTriggerExit(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && inside.Remove(body))
        {
            Debug.Log(body.name + " вийшов із зони контролю");
            UpdateIndicator();
        }
    }

    void Update()
    {
        if (inside.RemoveAll(b => b == null) > 0)
        {
            UpdateIndicator();
        }
    }

    void UpdateIndicator()
    {
        if (indicator != null)
        {
            indicator.material.color = inside.Count > 0 ? filledColor : emptyColor;
        }
    }
}
