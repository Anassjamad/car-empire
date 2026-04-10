using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;

    [Header("Pizza Ready Angle")]
    public float distance = 8f;
    public float height = 9f;
    public float yaw = 45f;
    public float pitch = 50f;
    public float lookAtHeight = 1.5f;

    [Header("Smoothing")]
    public float positionSmooth = 8f;
    public float rotationSmooth = 10f;

    void LateUpdate()
    {
        if (!target) return;

        Quaternion angle = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = angle * new Vector3(0f, 0f, -distance);
        Vector3 desiredPosition = target.position + Vector3.up * height + offset;
        Vector3 lookTarget = target.position + Vector3.up * lookAtHeight;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * positionSmooth);

        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * rotationSmooth);
    }
}
