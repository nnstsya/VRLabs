using Oculus.Interaction.Input;
using UnityEngine;
using UnityEngine.UI;

public class FingerTracker : MonoBehaviour
{
    public Hand leftHand;
    public Hand rightHand;
    public Text output;
    public float interval = 0.1f;

    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return;
        }
        timer = interval;

        string mode = "контролери";
        OVRInput.Controller active = OVRInput.GetActiveController();
        if (active == OVRInput.Controller.Hands || active == OVRInput.Controller.LHand || active == OVRInput.Controller.RHand)
        {
            mode = "руки";
        }
        output.text = "Режим вводу: " + mode + "\n\n" + HandInfo("Ліва рука", leftHand) + "\n" + HandInfo("Права рука", rightHand);
    }

    string HandInfo(string title, Hand hand)
    {
        if (hand == null || !hand.IsConnected)
        {
            return title + ": не відстежується\n";
        }

        string text = title + ":\n";
        text += "  вказівний " + Percent(hand.GetFingerPinchStrength(HandFinger.Index));
        text += "  середній " + Percent(hand.GetFingerPinchStrength(HandFinger.Middle));
        text += "  безіменний " + Percent(hand.GetFingerPinchStrength(HandFinger.Ring));
        text += "  мізинець " + Percent(hand.GetFingerPinchStrength(HandFinger.Pinky)) + "\n";

        Pose tip;
        if (hand.GetJointPose(HandJointId.HandIndexTip, out tip))
        {
            text += "  кінчик вказівного: " + tip.position.ToString("F2") + "\n";
        }

        if (hand.GetIndexFingerIsPinching())
        {
            text += "  жест: щипок\n";
        }
        else
        {
            text += "  жест: відкрита долоня\n";
        }
        return text;
    }

    string Percent(float value)
    {
        return Mathf.RoundToInt(value * 100f) + "%";
    }
}
