using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Transform head;
    public float moveSpeed = 1.5f;
    public float turnSpeed = 90f;

    void Update()
    {
        Vector2 leftStick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.LTouch);
        Vector2 rightStick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.RTouch);

        Vector3 forward = head.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = head.right;
        right.y = 0;
        right.Normalize();

        Vector3 move = forward * leftStick.y + right * leftStick.x;
        transform.position = transform.position + move * moveSpeed * Time.deltaTime;

        float turnAmount = rightStick.x * turnSpeed * Time.deltaTime;
        transform.RotateAround(head.position, Vector3.up, turnAmount);
    }
}
