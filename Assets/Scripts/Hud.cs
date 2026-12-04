using UnityEngine;

public class Hud : MonoBehaviour
{
    public static Hud instance;

    public TriggerZone zone;

    string message = "";
    float messageTimer;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
        }
    }

    public void ShowMessage(string text)
    {
        message = text;
        messageTimer = 3f;
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 16;

        string help = "WASD - рух, Shift - біг, Space - стрибок\n"
            + "Миша - огляд, Esc - звільнити курсор\n"
            + "E - взяти / покласти, ЛКМ - кинути\n"
            + "F - нова деталь, R - прибрати деталі\n\n"
            + "Деталей у зоні контролю: " + (zone != null ? zone.Count : 0);
        GUI.Box(new Rect(10, 10, 380, 135), "");
        GUI.Label(new Rect(20, 15, 370, 130), help);

        GUI.Label(new Rect(Screen.width / 2 - 5, Screen.height / 2 - 12, 20, 24), "+");

        if (messageTimer > 0f)
        {
            GUI.Label(new Rect(20, Screen.height - 40, 800, 30), message);
        }
    }
}
