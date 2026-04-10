using System.Collections.Generic;
using UnityEngine;

public class CarQueueLine : MonoBehaviour
{
    [Header("Queue Setup")]
    public Transform[] queuePoints;
    public Transform spawnPoint;
    public GameObject carPrefab;

    [Header("Queue Settings")]
    public int startCarCount = 4;
    public int maxCarsInLine = 6;

    [Header("Next Line")]
    public PaintQueueLine paintQueue; // 👈 veranderd

    [Header("Trajectory To Paint")]
    public Transform[] pathToPaint;

    private readonly List<GameObject> carsInLine = new List<GameObject>();

    public IReadOnlyList<GameObject> CarsInLine => carsInLine;

    private void Start()
    {
        InitialSpawn();
    }

    private void InitialSpawn()
    {
        int amount = Mathf.Min(startCarCount, queuePoints.Length);

        for (int i = 0; i < amount; i++)
        {
            GameObject car = SpawnCarAt(spawnPoint.position);
            carsInLine.Add(car);
        }

        RefreshQueueTargets(true);
    }

    private GameObject SpawnCarAt(Vector3 position)
    {
        GameObject car = Instantiate(carPrefab, position, Quaternion.identity);

        CarData data = car.GetComponent<CarData>();
        if (data != null)
        {
            data.SetState(CarState.WaitingForRepair);
        }

        return car;
    }

    public GameObject GetFrontCar()
    {
        if (carsInLine.Count == 0) return null;
        return carsInLine[0];
    }

    public bool HasFrontCar()
    {
        return carsInLine.Count > 0;
    }

    public void CompleteFrontCarAndSendToNext()
    {
        if (carsInLine.Count == 0) return;

        GameObject completedCar = carsInLine[0];
        carsInLine.RemoveAt(0);

        CarData data = completedCar.GetComponent<CarData>();
        if (data != null)
        {
            data.SetState(CarState.Repaired);
        }

        // 👇 hier sturen we naar paint queue
        if (paintQueue != null)
        {
            paintQueue.AddCar(completedCar, pathToPaint);
        }
        else
        {
            Debug.LogWarning("Geen PaintQueue gekoppeld!");
        }

        RefreshQueueTargets(false);
        SpawnNewCarIfNeeded();
    }

    private void SpawnNewCarIfNeeded()
    {
        if (carsInLine.Count >= maxCarsInLine) return;
        if (carsInLine.Count >= queuePoints.Length) return;

        GameObject newCar = SpawnCarAt(spawnPoint.position);
        carsInLine.Add(newCar);

        RefreshQueueTargets(false);
    }

    public void RefreshQueueTargets(bool snapInstantly = false)
    {
        for (int i = 0; i < carsInLine.Count; i++)
        {
            if (i >= queuePoints.Length) break;

            GameObject car = carsInLine[i];
            if (car == null) continue;

            CarMover mover = car.GetComponent<CarMover>();
            if (mover == null) continue;

            if (snapInstantly)
            {
                car.transform.position = queuePoints[i].position;

                Vector3 forward = queuePoints[i].forward;
                if (forward != Vector3.zero)
                    car.transform.rotation = Quaternion.LookRotation(forward);
            }
            else
            {
                mover.MoveTo(queuePoints[i]);
            }
        }
    }

    public bool IsFrontCarAtFrontPoint(float maxDistance = 0.15f)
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
}
