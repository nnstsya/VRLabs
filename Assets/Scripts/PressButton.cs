using Oculus.Interaction;
using UnityEngine;
using UnityEngine.Events;

public class PressButton : MonoBehaviour
{
    public PokeInteractable interactable;
    public Renderer cap;
    public Color normalColor = new Color(0.2f, 0.45f, 0.8f);
    public Color pressedColor = new Color(0.95f, 0.75f, 0.2f);
    public UnityEvent onPressed;

    void OnEnable()
    {
        interactable.WhenStateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        interactable.WhenStateChanged -= OnStateChanged;
    }

    void Start()
    {
        cap.material.color = normalColor;
    }

    void OnStateChanged(InteractableStateChangeArgs args)
    {
        if (args.NewState == InteractableState.Select)
        {
            cap.material.color = pressedColor;
            Debug.Log("Натиснуто кнопку " + name);
            onPressed.Invoke();
        }
        else if (args.PreviousState == InteractableState.Select)
        {
            cap.material.color = normalColor;
        }
    }
}
