using System.Collections.Generic;
using UnityEngine;

public class PaintQueueLine : MonoBehaviour
{
    [Header("Queue Setup")]
    public Transform[] queuePoints;

    [Header("Queue Settings")]
    public int maxCarsInLine = 5;

    private readonly List<GameObject> carsInLine = new List<GameObject>();

    public IReadOnlyList<GameObject> CarsInLine => carsInLine;

    public GameObject GetFrontCar()
    {
        if (carsInLine.Count == 0) return null;
        return carsInLine[0];
    }

    public bool HasFrontCar()
    {
        return carsInLine.Count > 0;
    }

    public bool HasSpace()
    {
        return carsInLine.Count < maxCarsInLine && carsInLine.Count < queuePoints.Length;
    }

    public bool AddCar(GameObject car, Transform[] entryPath = null)
    {
        if (car == null) return false;

        if (carsInLine.Count >= maxCarsInLine)
        {
            Debug.Log("Paint queue is vol!");
            return false;
        }

        carsInLine.Add(car);

        CarData data = car.GetComponent<CarData>();
        if (data != null)
        {
            data.SetState(CarState.WaitingForPaint);
        }

        MoveCarToQueueIndex(carsInLine.Count - 1, entryPath);
        return true;
    }

    public GameObject CompleteFrontCar()
    {
        if (carsInLine.Count == 0) return null;

        GameObject car = carsInLine[0];
        carsInLine.RemoveAt(0);

        RefreshQueueTargets(false);
        return car;
    }

    public void RefreshQueueTargets(bool snapInstantly = false)
    {
        for (int i = 0; i < carsInLine.Count; i++)
        {
            if (i >= queuePoints.Length) break;

            MoveCarToQueueIndex(i, null, snapInstantly);
        }
    }

    public bool IsFrontCarAtFrontPoint(float maxDistance = 0.2f)
    {
        if (carsInLine.Count == 0 || queuePoints.Length == 0) return false;

        GameObject frontCar = carsInLine[0];
        if (frontCar == null) return false;

        float dist = Vector3.Distance(
            frontCar.transform.position,
            queuePoints[0].position
        );

        return dist <= maxDistance;
    }

    private void MoveCarToQueueIndex(int index, Transform[] entryPath = null, bool snapInstantly = false)
    {
        if (index < 0 || index >= carsInLine.Count) return;
        if (index >= queuePoints.Length) return;

        GameObject car = carsInLine[index];
        if (car == null) return;

        Transform targetPoint = queuePoints[index];

        if (snapInstantly)
        {
            car.transform.position = targetPoint.position;

            Vector3 forward = targetPoint.forward;
            if (forward != Vector3.zero)
                car.transform.rotation = Quaternion.LookRotation(forward);

            return;
        }

        CarMover mover = car.GetComponent<CarMover>();
        if (mover == null) return;

        if (entryPath != null && entryPath.Length > 0)
        {
            mover.MoveAlongPath(entryPath, targetPoint);
            return;
        }

        mover.MoveTo(targetPoint);
    }
}
