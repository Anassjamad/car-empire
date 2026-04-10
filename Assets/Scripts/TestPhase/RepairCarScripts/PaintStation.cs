using UnityEngine;

public class PaintStation : MonoBehaviour
{
    [Header("References")]
    public PaintQueueLine paintQueue;
    public SellQueueLine sellQueue;
    public PlayerPresence playerPresence;
    public PaintGarage paintGarage;

    [Header("Garage Points")]
    public Transform boothPoint;   // binnen in de paint booth
    public Transform exitPoint;
    public Transform[] pathIntoBooth;
    public Transform[] pathToExit;

    [Header("Trajectory To Sell")]
    public Transform[] pathToSell;

    [Header("Paint Settings")]
    public float paintTime = 2f;

    private GameObject currentCar;
    private float timer;

    private bool carMovingIntoBooth = false;
    private bool carInBooth = false;
    private bool entranceClosed = false;
    private bool waitingForExitDoor = false;
    private bool carMovingToExit = false;
    private bool carAtExit = false;
    private bool isPainting = false;

    private void Update()
    {
        TryAssignFrontCar();

        if (currentCar == null) return;

        // 1) Zodra auto op queuePoint[0] staat → automatisch booth in
        if (!carMovingIntoBooth && !carInBooth && paintQueue.IsFrontCarAtFrontPoint() && CanStartPaint())
        {
            MoveCarIntoBooth();
        }

        // 2) Zodra auto binnen is → deuren dicht
        if (carInBooth && !entranceClosed)
        {
            if (paintGarage != null && paintGarage.IsEntranceOpen && !paintGarage.IsEntranceMoving)
            {
                paintGarage.CloseEntrance();
            }

            if (paintGarage != null && !paintGarage.IsEntranceMoving && !paintGarage.IsEntranceOpen)
            {
                entranceClosed = true;
            }
        }

        // 3) Als paint klaar is → wachten tot exit open is
        if (waitingForExitDoor)
        {
            if (paintGarage != null && !paintGarage.IsExitOpen && !paintGarage.IsExitMoving)
            {
                paintGarage.OpenExit();
            }

            if (paintGarage != null && !paintGarage.IsExitMoving && paintGarage.IsExitOpen)
            {
                MoveCarToExit();
            }

            return;
        }

        if (carMovingToExit) return;

        if (carAtExit)
        {
            SendCarToSell();
            return;
        }

        // 4) Paint pas als speler erbij staat
        if (!CanPaint())
        {
            isPainting = false;
            return;
        }

        isPainting = true;
        timer += Time.deltaTime;

        CarData data = currentCar.GetComponent<CarData>();
        if (data != null)
        {
            data.SetState(CarState.Painting);
        }

        if (timer >= paintTime)
        {
            FinishPaint();
        }
    }

    private void TryAssignFrontCar()
    {
        if (paintQueue == null) return;

        GameObject frontCar = paintQueue.GetFrontCar();

        if (frontCar != currentCar)
        {
            currentCar = frontCar;
            timer = 0f;
            isPainting = false;
            carMovingIntoBooth = false;
            carInBooth = false;
            entranceClosed = false;
            waitingForExitDoor = false;
            carMovingToExit = false;
            carAtExit = false;
        }
    }

    private bool CanPaint()
    {
        if (currentCar == null) return false;
        if (!playerPresence.IsPlayerInside) return false;
        if (!carInBooth) return false;
        if (!entranceClosed) return false;
        if (!CanStartPaint()) return false;
        if (paintGarage == null) return false;
        if (paintGarage.IsMoving) return false;
        if (paintGarage.IsEntranceOpen) return false;
        if (paintGarage.IsExitOpen) return false;

        return true;
    }

    private bool CanStartPaint()
    {
        if (paintQueue == null) return false;
        if (sellQueue == null) return false;

        return sellQueue.HasSpace();
    }

    private void MoveCarIntoBooth()
    {
        if (currentCar == null || boothPoint == null) return;

        CarMover mover = currentCar.GetComponent<CarMover>();
        if (mover == null) return;

        carMovingIntoBooth = true;

        // deuren eerst open laten (voor de zekerheid)
        if (paintGarage != null && !paintGarage.IsEntranceOpen && !paintGarage.IsEntranceMoving)
        {
            paintGarage.OpenEntrance();
        }

        mover.MoveAlongPath(pathIntoBooth, boothPoint, () =>
        {
            if (currentCar == null) return;

            currentCar.transform.position = boothPoint.position;
            currentCar.transform.rotation = boothPoint.rotation;

            carInBooth = true;
            carMovingIntoBooth = false;
        });
    }

    private void FinishPaint()
    {
        if (currentCar == null) return;

        CarData data = currentCar.GetComponent<CarData>();
        if (data != null)
        {
            data.SetPaintColor(Random.ColorHSV());
            data.MarkPainted();
            data.SetState(CarState.Painted);
        }

        isPainting = false;
        timer = 0f;

        // uitgang open voor vertrek
        if (paintGarage != null)
        {
            paintGarage.OpenExit();
        }

        waitingForExitDoor = true;
    }

    private void MoveCarToExit()
    {
        if (currentCar == null || exitPoint == null) return;

        CarMover mover = currentCar.GetComponent<CarMover>();
        if (mover == null) return;

        carMovingToExit = true;
        waitingForExitDoor = false;

        mover.MoveAlongPath(pathToExit, exitPoint, () =>
        {
            if (currentCar == null) return;

            currentCar.transform.position = exitPoint.position;
            currentCar.transform.rotation = exitPoint.rotation;
            carMovingToExit = false;
            carAtExit = true;

            if (paintGarage != null)
            {
                paintGarage.CloseExit();
            }
        });
    }

    private void SendCarToSell()
    {
        if (currentCar == null) return;

        GameObject carToSend = paintQueue.CompleteFrontCar();
        if (carToSend == null) return;

        bool added = false;

        if (sellQueue != null)
        {
            added = sellQueue.AddCar(carToSend, pathToSell);
        }

        if (!added)
        {
            Debug.Log("Sell queue vol! Auto blijft in paint line.");
            paintQueue.AddCar(carToSend);
            return;
        }

        currentCar = null;
        timer = 0f;
        isPainting = false;
        carMovingIntoBooth = false;
        carInBooth = false;
        entranceClosed = false;
        waitingForExitDoor = false;
        carMovingToExit = false;
        carAtExit = false;
    }

    public float GetProgressNormalized()
    {
        if (!isPainting || paintTime <= 0f) return 0f;
        return Mathf.Clamp01(timer / paintTime);
    }
}
