using UnityEngine;

public class LeftHandGrabber : MonoBehaviour
{
    public float grabRadius = 0.2f;
    public Vector3 holdOffset = new Vector3(0f, 0f, 0.08f);

    Ingredient held;

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Three))
        {
            PressGrab();
        }
    }

    [ContextMenu("Test: Press X")]
    public void PressGrab()
    {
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

        if (closest != null)
        {
            held = closest;
            held.Grab(transform, holdOffset);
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
