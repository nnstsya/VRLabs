using Oculus.Interaction;
using UnityEngine;

public class SnapZoneFeedback : MonoBehaviour
{
    public SnapInteractable snapZone;
    public Renderer indicator;
    public Color emptyColor = new Color(0.8f, 0.2f, 0.2f);
    public Color filledColor = new Color(0.2f, 0.8f, 0.3f);

    int count;

    void OnEnable()
    {
        snapZone.WhenSelectingInteractorViewAdded += OnSnapped;
        snapZone.WhenSelectingInteractorViewRemoved += OnReleased;
    }

    void OnDisable()
    {
        snapZone.WhenSelectingInteractorViewAdded -= OnSnapped;
        snapZone.WhenSelectingInteractorViewRemoved -= OnReleased;
    }

    void Start()
    {
        indicator.material.color = emptyColor;
    }

    public int Count
    {
        get { return count; }
    }

    void OnSnapped(IInteractorView view)
    {
        count++;
        indicator.material.color = filledColor;
        Debug.Log(DetailName(view) + " зафіксовано в монтажному пазі");
    }

    void OnReleased(IInteractorView view)
    {
        count--;
        if (count <= 0)
        {
            count = 0;
            indicator.material.color = emptyColor;
        }
        Debug.Log(DetailName(view) + " знято з монтажного паза");
    }

    string DetailName(IInteractorView view)
    {
        MonoBehaviour interactor = view as MonoBehaviour;
        if (interactor != null && interactor.transform.parent != null)
        {
            return interactor.transform.parent.name;
        }
        return "Деталь";
    }
}
