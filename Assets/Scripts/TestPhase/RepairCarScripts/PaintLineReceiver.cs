using System.Collections.Generic;
using UnityEngine;

public class PaintLineReceiver : MonoBehaviour
{
    [Header("Path")]
    public Transform entryPoint;
    public Transform paintPoint;
    public Transform exitPoint;

    [Header("Optional")]
    public bool autoSendToPaintPoint = true;

    private readonly Queue<GameObject> paintQueue = new Queue<GameObject>();
    private GameObject activeCar;

    public void ReceiveCar(GameObject car)
    {
        if (car == null) return;

        CarData data = car.GetComponent<CarData>();
        if (data != null)
        {
            data.SetState(CarState.MovingToPaint);
        }

        paintQueue.Enqueue(car);
        TryProcessNextCar();
    }

    private void TryProcessNextCar()
    {
        if (activeCar != null) return;
        if (paintQueue.Count == 0) return;

        activeCar = paintQueue.Dequeue();

        CarMover mover = activeCar.GetComponent<CarMover>();
        if (mover == null)
        {
            activeCar = null;
            return;
        }

        mover.MoveTo(entryPoint, () =>
        {
            if (autoSendToPaintPoint)
            {
                MoveActiveCarToPaintPoint();
            }
        });
    }

    public void MoveActiveCarToPaintPoint()
    {
        if (activeCar == null) return;

        CarMover mover = activeCar.GetComponent<CarMover>();
        CarData data = activeCar.GetComponent<CarData>();

        if (data != null)
        {
            data.SetState(CarState.WaitingForPaint);
        }

        mover.MoveTo(paintPoint);
    }

    public GameObject GetActiveCar()
    {
        return activeCar;
    }

    public void FinishPaintingAndExit()
    {
        if (activeCar == null) return;

        GameObject finishedCar = activeCar;
        CarMover mover = finishedCar.GetComponent<CarMover>();
        CarData data = finishedCar.GetComponent<CarData>();

        if (data != null)
        {
            data.SetState(CarState.Painted);
        }

        mover.MoveTo(exitPoint, () =>
        {
            CarData exitData = finishedCar.GetComponent<CarData>();
            if (exitData != null)
            {
                exitData.SetState(CarState.ReadyToSell);
            }

            activeCar = null;
            TryProcessNextCar();
        });
    }
}