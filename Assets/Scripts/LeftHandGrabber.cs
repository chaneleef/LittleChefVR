using UnityEngine;

public class LeftHandGrabber : MonoBehaviour
{
    public float grabRadius = 0.2f;
    public float pointDistance = 2f;
    public float lineWidth = 0.005f;
    public Vector3 holdOffset = new Vector3(0f, 0f, 0.08f);

    Ingredient held;
    LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();

        if (line != null)
        {
            line.positionCount = 2;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
        }
    }

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Three))
        {
            PressGrab();
        }

        DrawPointer();
    }

    [ContextMenu("Test: Press X")]
    public void PressGrab()
    {
        Debug.Log("X pressed");

        if (held != null)
        {
            Drop();
        }
        else
        {
            TryGrab();
        }
    }

    void TryGrab()
    {
        Ingredient target = FindClosest();

        if (target == null)
        {
            target = FindPointedAt();
        }

        if (target != null)
        {
            held = target;
            held.Grab(transform, holdOffset);
            Debug.Log("Grabbed " + held.type);
        }
        else
        {
            Debug.Log("Nothing close or pointed at");
        }
    }

    Ingredient FindClosest()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, grabRadius);

        Ingredient closest = null;
        float closestDistance = 999f;

        for (int i = 0; i < hits.Length; i++)
        {
            Ingredient ingredient = hits[i].GetComponentInParent<Ingredient>();

            if (ingredient != null && !ingredient.IsHeld)
            {
                float distance = Vector3.Distance(transform.position, ingredient.transform.position);

                if (distance < closestDistance)
                {
                    closest = ingredient;
                    closestDistance = distance;
                }
            }
        }

        return closest;
    }

    Ingredient FindPointedAt()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, pointDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            Ingredient ingredient = hit.collider.GetComponentInParent<Ingredient>();

            if (ingredient != null && !ingredient.IsHeld)
            {
                return ingredient;
            }
        }

        return null;
    }

    void DrawPointer()
    {
        if (line == null)
        {
            return;
        }

        if (held != null)
        {
            line.enabled = false;
            return;
        }

        line.enabled = true;
        line.SetPosition(0, transform.position);

        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, pointDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            line.SetPosition(1, hit.point);
        }
        else
        {
            line.SetPosition(1, transform.position + transform.forward * pointDistance);
        }
    }

    void Drop()
    {
        held.Release();
        held = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, grabRadius);
    }
}
