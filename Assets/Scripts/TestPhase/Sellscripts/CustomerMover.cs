using UnityEngine;
using System;

public class CustomerMover : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotateSpeed = 8f;
    public float stopDistance = 0.05f;

    private Transform currentTarget;
    private Action onArrived;

    public bool IsMoving => currentTarget != null;

    private void Update()
    {
        if (currentTarget == null) return;

        Vector3 direction = currentTarget.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= stopDistance)
        {
            transform.position = new Vector3(
                currentTarget.position.x,
                transform.position.y,
                currentTarget.position.z
            );

            currentTarget = null;
            onArrived?.Invoke();
            onArrived = null;
            return;
        }

        Vector3 moveDir = direction.normalized;
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotateSpeed * Time.deltaTime
            );
        }
    }

    public void MoveTo(Transform target, Action arrivedCallback = null)
    {
        currentTarget = target;
        onArrived = arrivedCallback;
    }

    public void StopMoving()
    {
        currentTarget = null;
        onArrived = null;
    }
}