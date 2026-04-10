using UnityEngine;
using System.Collections;

public class RepairLift : MonoBehaviour
{
    [Header("Lift")]
    public Transform liftPlatform;
    public float liftHeight = 2f;
    public float liftSpeed = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;

    public bool IsUp { get; private set; }
    public bool IsMoving { get; private set; }

    private void Start()
    {
        startPos = liftPlatform.position;
        targetPos = startPos + Vector3.up * liftHeight;
    }

    public void Raise()
    {
        if (IsMoving || IsUp) return;

        StopAllCoroutines();
        StartCoroutine(MoveLift(targetPos, true));
    }

    public void Lower()
    {
        if (IsMoving || !IsUp) return;

        StopAllCoroutines();
        StartCoroutine(MoveLift(startPos, false));
    }

    private IEnumerator MoveLift(Vector3 target, bool goingUp)
    {
        IsMoving = true;

        while (Vector3.Distance(liftPlatform.position, target) > 0.01f)
        {
            liftPlatform.position = Vector3.MoveTowards(
                liftPlatform.position,
                target,
                liftSpeed * Time.deltaTime
            );

            yield return null;
        }

        liftPlatform.position = target;
        IsUp = goingUp;
        IsMoving = false;
    }
}