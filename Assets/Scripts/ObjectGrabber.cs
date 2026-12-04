using UnityEngine;

public class ObjectGrabber : MonoBehaviour
{
    public Transform holdPoint;
    public float reach = 3f;
    public float maxMass = 20f;
    public float throwSpeed = 8f;

    Rigidbody held;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (held == null)
            {
                TryGrab();
            }
            else
            {
                Drop();
            }
        }

        if (held != null && Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked)
        {
            Rigidbody body = held;
            Drop();
            body.linearVelocity = transform.forward * throwSpeed;
        }
    }

    void FixedUpdate()
    {
        if (held != null)
        {
            held.linearVelocity = (holdPoint.position - held.position) * 15f;
            held.angularVelocity = Vector3.zero;
        }
    }

    void TryGrab()
    {
        RaycastHit hit;
        if (!Physics.Raycast(transform.position, transform.forward, out hit, reach))
        {
            return;
        }

        Rigidbody body = hit.rigidbody;
        if (body == null || body.isKinematic || body.mass > maxMass)
        {
            return;
        }

        held = body;
        held.useGravity = false;
        if (Hud.instance != null)
        {
            Hud.instance.ShowMessage("Взято: " + held.name);
        }
    }

    void Drop()
    {
        held.useGravity = true;
        held = null;
    }
}
