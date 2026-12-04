using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
    public float minImpactSpeed = 1.5f;
    public Color hitColor = Color.red;
    public float flashTime = 0.3f;

    Renderer[] renderers;
    Color[] baseColors;
    float timer;

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i].material.color;
        }
    }

    void Update()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                SetColor(false);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (speed < minImpactSpeed)
        {
            return;
        }

        string text = name + " вдарився об " + collision.gameObject.name + ", швидкість " + speed.ToString("F1") + " м/с";
        Debug.Log(text);
        if (Hud.instance != null)
        {
            Hud.instance.ShowMessage(text);
        }

        timer = flashTime;
        SetColor(true);
    }

    void SetColor(bool hit)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = hit ? hitColor : baseColors[i];
        }
    }
}
