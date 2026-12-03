using UnityEngine;

public class KnifeChopper : MonoBehaviour
{
    public Transform knife;
    public CuttingBoard board;
    public Vector3 knifeHoldOffset = new Vector3(0f, 0f, 0.1f);
    public Vector3 knifeHoldRotation = new Vector3(0f, 0f, 0f);
    public float maxDistance = 0.6f;
    public float chopDistance = 0.1f;
    public bool testTriggerHeld = false;

    Transform knifeParent;
    Vector3 knifeStartPosition;
    Quaternion knifeStartRotation;

    bool chopping = false;
    bool waitingForDown = true;
    float topY;
    float bottomY;

    void Start()
    {
        knifeParent = knife.parent;
        knifeStartPosition = knife.localPosition;
        knifeStartRotation = knife.localRotation;
    }

    void Update()
    {
        bool triggerHeld = OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger) || testTriggerHeld;
        float distanceToBoard = Vector3.Distance(transform.position, board.transform.position);

        if (!chopping && triggerHeld && board.HasRawIngredient() && distanceToBoard < maxDistance)
        {
            StartChopping();
        }

        if (chopping && !triggerHeld)
        {
            StopChopping();
        }

        if (chopping)
        {
            CheckChopMotion();
        }
    }

    void StartChopping()
    {
        chopping = true;
        knife.SetParent(transform);
        knife.localPosition = knifeHoldOffset;
        knife.localRotation = Quaternion.Euler(knifeHoldRotation);
        waitingForDown = true;
        topY = transform.position.y;
    }

    void StopChopping()
    {
        chopping = false;
        knife.SetParent(knifeParent);
        knife.localPosition = knifeStartPosition;
        knife.localRotation = knifeStartRotation;
    }

    void CheckChopMotion()
    {
        float handY = transform.position.y;

        if (waitingForDown)
        {
            if (handY > topY)
            {
                topY = handY;
            }

            if (topY - handY > chopDistance)
            {
                board.AddChop();
                waitingForDown = false;
                bottomY = handY;
            }
        }
        else
        {
            if (handY < bottomY)
            {
                bottomY = handY;
            }

            if (handY - bottomY > chopDistance)
            {
                waitingForDown = true;
                topY = handY;
            }
        }
    }

    [ContextMenu("Test: Toggle Trigger")]
    public void ToggleTestTrigger()
    {
        testTriggerHeld = !testTriggerHeld;
        Debug.Log("Test trigger held: " + testTriggerHeld);
    }
}
