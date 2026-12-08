using Oculus.Interaction;
using UnityEngine;

public class InfoCard : MonoBehaviour
{
    public RayInteractable interactable;
    public GameObject card;

    bool pinned;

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
        card.SetActive(false);
    }

    void OnStateChanged(InteractableStateChangeArgs args)
    {
        if (args.NewState == InteractableState.Select)
        {
            pinned = !pinned;
            card.SetActive(true);
        }
        else if (args.NewState == InteractableState.Hover)
        {
            card.SetActive(true);
        }
        else if (args.NewState == InteractableState.Normal && !pinned)
        {
            card.SetActive(false);
        }
    }

    void LateUpdate()
    {
        if (!card.activeSelf || Camera.main == null)
        {
            return;
        }

        Vector3 direction = card.transform.position - Camera.main.transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            card.transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
