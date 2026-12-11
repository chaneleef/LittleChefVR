using UnityEngine;

public class RollingPin : MonoBehaviour
{
    public Transform rollingPin;
    public Transform head;
    public CuttingBoard board;
    public Vector3 pinHoldOffset = new Vector3(0f, 0f, 0.1f);
    public Vector3 pinHoldRotation = new Vector3(0f, 90f, 0f);
    public float maxDistance = 1f;
    public float rollDistance = 0.1f;
    public bool testGripHeld = false;

    Transform pinParent;
    Vector3 pinStartPosition;
    Quaternion pinStartRotation;

    bool rolling = false;
    bool waitingForForward = true;
    Vector3 rollDirection;
    float farthest;
    float nearest;

    void Start()
    {
        pinParent = rollingPin.parent;
        pinStartPosition = rollingPin.localPosition;
        pinStartRotation = rollingPin.localRotation;
    }

    void Update()
    {
        bool gripHeld = OVRInput.Get(OVRInput.Button.SecondaryHandTrigger) || testGripHeld;
        float distanceToBoard = Vector3.Distance(transform.position, board.transform.position);

        if (!rolling && gripHeld && board.HasRawDough() && distanceToBoard < maxDistance)
        {
            StartRolling();
        }

        if (rolling && !gripHeld)
        {
            StopRolling();
        }

        if (rolling)
        {
            CheckRollMotion();
        }
    }

    void StartRolling()
    {
        rolling = true;
        rollingPin.SetParent(transform);
        rollingPin.localPosition = pinHoldOffset;
        rollingPin.localRotation = Quaternion.Euler(pinHoldRotation);

        rollDirection = head.forward;
        rollDirection.y = 0;
        rollDirection.Normalize();

        waitingForForward = true;
        nearest = HandAlongRoll();
    }

    void StopRolling()
    {
        rolling = false;
        rollingPin.SetParent(pinParent);
        rollingPin.localPosition = pinStartPosition;
        rollingPin.localRotation = pinStartRotation;
    }

    float HandAlongRoll()
    {
        return Vector3.Dot(transform.position, rollDirection);
    }

    void CheckRollMotion()
    {
        float handPosition = HandAlongRoll();

        if (waitingForForward)
        {
            if (handPosition < nearest)
            {
                nearest = handPosition;
            }

            if (handPosition - nearest > rollDistance)
            {
                waitingForForward = false;
                farthest = handPosition;
            }
        }
        else
        {
            if (handPosition > farthest)
            {
                farthest = handPosition;
            }

            if (farthest - handPosition > rollDistance)
            {
                board.AddRoll();
                waitingForForward = true;
                nearest = handPosition;
            }
        }
    }

    [ContextMenu("Test: Toggle Grip")]
    public void ToggleTestGrip()
    {
        testGripHeld = !testGripHeld;
        Debug.Log("Test grip held: " + testGripHeld);
    }
}
