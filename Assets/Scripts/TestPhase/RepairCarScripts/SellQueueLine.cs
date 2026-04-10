using System.Collections.Generic;
using UnityEngine;

public class SellQueueLine : MonoBehaviour
{
    [Header("Sell Spots")]
    public Transform[] sellSpots;

    [Header("Settings")]
    public int maxCarsInLine = 5;

    private readonly List<GameObject> carsInLine = new List<GameObject>();

    public IReadOnlyList<GameObject> CarsInLine => carsInLine;

    public bool HasCars()
    {
        return carsInLine.Count > 0;
    }

    public GameObject GetFirstCar()
    {
        if (carsInLine.Count == 0) return null;
        return carsInLine[0];
    }

    public bool HasSpace()
    {
        return carsInLine.Count < maxCarsInLine && carsInLine.Count < sellSpots.Length;
    }

    public bool AddCar(GameObject car, Transform[] entryPath = null)
    {
        if (car == null) return false;

        if (carsInLine.Count >= maxCarsInLine)
        {
            Debug.Log("Sell line is vol!");
            return false;
        }

        if (carsInLine.Count >= sellSpots.Length)
        {
            Debug.Log("Geen vrije sell spots meer!");
            return false;
        }

        carsInLine.Add(car);

        CarData data = car.GetComponent<CarData>();
        if (data != null)
        {
            data.SetState(CarState.ReadyToSell);
        }

        // 👇 auto krijgt gewoon zijn eigen vaste plek
        int spotIndex = carsInLine.Count - 1;
        Transform targetSpot = sellSpots[spotIndex];

        CarMover mover = car.GetComponent<CarMover>();
        if (mover != null)
        {
            if (entryPath != null && entryPath.Length > 0)
            {
                mover.MoveAlongPath(entryPath, targetSpot, () =>
                {
                    car.transform.position = targetSpot.position;
                    car.transform.rotation = targetSpot.rotation;
                });
            }
            else
            {
                mover.MoveTo(targetSpot, () =>
                {
                    car.transform.position = targetSpot.position;
                    car.transform.rotation = targetSpot.rotation;
                });
            }
        }
        else
        {
            car.transform.position = targetSpot.position;
            car.transform.rotation = targetSpot.rotation;
        }

        return true;
    }

    public GameObject CompleteFirstCar()
    {
        if (carsInLine.Count == 0) return null;

        GameObject soldCar = carsInLine[0];
        carsInLine.RemoveAt(0);

        // ❌ GEEN RefreshQueueTargets() meer
        // Auto's blijven gewoon op hun plek staan

        return soldCar;
    }
}
