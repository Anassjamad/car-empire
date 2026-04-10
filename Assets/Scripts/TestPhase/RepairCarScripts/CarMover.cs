using UnityEngine;
using System;
using System.Collections.Generic;

public class CarMover : MonoBehaviour
{
    [Header("Move Settings")]
    public float moveSpeed = 4f;
    public float rotateSpeed = 8f;
    public float stopDistance = 0.05f;

    private Transform currentTarget;
    private Action onArrived;
    private readonly Queue<Transform> pathTargets = new Queue<Transform>();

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

            Transform arrivedTarget = currentTarget;
            currentTarget = null;

            TryContinuePathOrFinish();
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
        pathTargets.Clear();
        currentTarget = target;
        onArrived = arrivedCallback;
    }

    public void MoveAlongPath(Transform[] waypoints, Transform finalTarget = null, Action arrivedCallback = null)
    {
        pathTargets.Clear();

        if (waypoints != null)
        {
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] != null)
                {
                    pathTargets.Enqueue(waypoints[i]);
                }
            }
        }

        if (finalTarget != null)
        {
            pathTargets.Enqueue(finalTarget);
        }

        onArrived = arrivedCallback;
        currentTarget = pathTargets.Count > 0 ? pathTargets.Dequeue() : null;

        if (currentTarget == null)
        {
            onArrived?.Invoke();
            onArrived = null;
        }
    }

    public void StopMoving()
    {
        pathTargets.Clear();
        currentTarget = null;
        onArrived = null;
    }

    private void TryContinuePathOrFinish()
    {
        if (pathTargets.Count > 0)
        {
            currentTarget = pathTargets.Dequeue();
            return;
        }

        onArrived?.Invoke();
        onArrived = null;
    }
}
