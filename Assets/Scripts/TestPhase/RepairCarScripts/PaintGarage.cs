using UnityEngine;
using System.Collections;

public class PaintGarage : MonoBehaviour
{
    [Header("Entrance Doors")]
    public Transform entranceDoorLeft;
    public Transform entranceDoorRight;

    [Header("Exit Doors")]
    public Transform exitDoorLeft;
    public Transform exitDoorRight;

    [Header("Door Settings")]
    public float doorSpeed = 2f;
    public float openDistance = 2f;

    [Header("Entrance Open Direction")]
    public Vector3 entranceLeftOpenDirection = Vector3.left;
    public Vector3 entranceRightOpenDirection = Vector3.right;

    [Header("Exit Open Direction")]
    public Vector3 exitLeftOpenDirection = Vector3.left;
    public Vector3 exitRightOpenDirection = Vector3.right;

    private Vector3 entranceLeftClosedLocalPos;
    private Vector3 entranceRightClosedLocalPos;
    private Vector3 entranceLeftOpenLocalPos;
    private Vector3 entranceRightOpenLocalPos;

    private Vector3 exitLeftClosedLocalPos;
    private Vector3 exitRightClosedLocalPos;
    private Vector3 exitLeftOpenLocalPos;
    private Vector3 exitRightOpenLocalPos;

    private Coroutine entranceRoutine;
    private Coroutine exitRoutine;

    public bool IsEntranceOpen { get; private set; } = true;
    public bool IsExitOpen { get; private set; } = false;
    public bool IsEntranceMoving { get; private set; }
    public bool IsExitMoving { get; private set; }
    public bool IsMoving => IsEntranceMoving || IsExitMoving;

    private void Start()
    {
        CacheDoorPositions();
    }

    public void OpenEntrance()
    {
        if (IsEntranceMoving || IsEntranceOpen) return;
        if (entranceDoorLeft == null || entranceDoorRight == null) return;

        if (entranceRoutine != null)
        {
            StopCoroutine(entranceRoutine);
        }

        entranceRoutine = StartCoroutine(MoveDoorPair(
            entranceDoorLeft,
            entranceDoorRight,
            entranceLeftOpenLocalPos,
            entranceRightOpenLocalPos,
            true,
            true
        ));
    }

    public void CloseEntrance()
    {
        if (IsEntranceMoving || !IsEntranceOpen) return;
        if (entranceDoorLeft == null || entranceDoorRight == null) return;

        if (entranceRoutine != null)
        {
            StopCoroutine(entranceRoutine);
        }

        entranceRoutine = StartCoroutine(MoveDoorPair(
            entranceDoorLeft,
            entranceDoorRight,
            entranceLeftClosedLocalPos,
            entranceRightClosedLocalPos,
            false,
            true
        ));
    }

    public void OpenExit()
    {
        if (IsExitMoving || IsExitOpen) return;
        if (exitDoorLeft == null || exitDoorRight == null) return;

        if (exitRoutine != null)
        {
            StopCoroutine(exitRoutine);
        }

        exitRoutine = StartCoroutine(MoveDoorPair(
            exitDoorLeft,
            exitDoorRight,
            exitLeftOpenLocalPos,
            exitRightOpenLocalPos,
            true,
            false
        ));
    }

    public void CloseExit()
    {
        if (IsExitMoving || !IsExitOpen) return;
        if (exitDoorLeft == null || exitDoorRight == null) return;

        if (exitRoutine != null)
        {
            StopCoroutine(exitRoutine);
        }

        exitRoutine = StartCoroutine(MoveDoorPair(
            exitDoorLeft,
            exitDoorRight,
            exitLeftClosedLocalPos,
            exitRightClosedLocalPos,
            false,
            false
        ));
    }

    private void CacheDoorPositions()
    {
        if (entranceDoorLeft != null)
        {
            entranceLeftClosedLocalPos = entranceDoorLeft.localPosition;
            entranceLeftOpenLocalPos = entranceLeftClosedLocalPos + entranceLeftOpenDirection.normalized * openDistance;
        }

        if (entranceDoorRight != null)
        {
            entranceRightClosedLocalPos = entranceDoorRight.localPosition;
            entranceRightOpenLocalPos = entranceRightClosedLocalPos + entranceRightOpenDirection.normalized * openDistance;
        }

        if (exitDoorLeft != null)
        {
            exitLeftClosedLocalPos = exitDoorLeft.localPosition;
            exitLeftOpenLocalPos = exitLeftClosedLocalPos + exitLeftOpenDirection.normalized * openDistance;
        }

        if (exitDoorRight != null)
        {
            exitRightClosedLocalPos = exitDoorRight.localPosition;
            exitRightOpenLocalPos = exitRightClosedLocalPos + exitRightOpenDirection.normalized * openDistance;
        }
    }

    private IEnumerator MoveDoorPair(
        Transform leftDoor,
        Transform rightDoor,
        Vector3 leftTarget,
        Vector3 rightTarget,
        bool opening,
        bool entranceSide
    )
    {
        SetDoorMoving(entranceSide, true);

        while (
            Vector3.Distance(leftDoor.localPosition, leftTarget) > 0.01f ||
            Vector3.Distance(rightDoor.localPosition, rightTarget) > 0.01f
        )
        {
            leftDoor.localPosition = Vector3.MoveTowards(
                leftDoor.localPosition,
                leftTarget,
                doorSpeed * Time.deltaTime
            );

            rightDoor.localPosition = Vector3.MoveTowards(
                rightDoor.localPosition,
                rightTarget,
                doorSpeed * Time.deltaTime
            );

            yield return null;
        }

        leftDoor.localPosition = leftTarget;
        rightDoor.localPosition = rightTarget;

        SetDoorOpenState(entranceSide, opening);
        SetDoorMoving(entranceSide, false);
    }

    private void SetDoorMoving(bool entranceSide, bool moving)
    {
        if (entranceSide)
        {
            IsEntranceMoving = moving;
            return;
        }

        IsExitMoving = moving;
    }

    private void SetDoorOpenState(bool entranceSide, bool opening)
    {
        if (entranceSide)
        {
            IsEntranceOpen = opening;
            return;
        }

        IsExitOpen = opening;
    }
}
