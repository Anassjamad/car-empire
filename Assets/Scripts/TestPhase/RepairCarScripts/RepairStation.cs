using UnityEngine;

public class RepairStation : MonoBehaviour
{
    [Header("References")]
    public CarQueueLine repairLine;
    public PlayerPresence playerPresence;

    [Header("Lift")]
    public RepairLift repairLift;
    public Transform liftPlatform;

    [Header("Repair Settings")]
    public float repairDuration = 3f;

    private GameObject currentCar;
    private float repairProgress;

    private bool isRepairing;
    private bool carOnLift = false;
    private bool waitingToSendAfterLower = false;

    private void Update()
    {
        TryAssignFrontCar();

        if (currentCar == null) return;

        // 1) Auto op lift zetten zodra hij op queue point 0 staat
        if (!carOnLift && repairLine.IsFrontCarAtFrontPoint() && CanStartRepair())
        {
            PutCarOnLift();
            repairLift.Raise(); // meteen omhoog
        }

        // 2) Als repair klaar is en lift zakt nog → wachten
        if (waitingToSendAfterLower)
        {
            if (!repairLift.IsMoving && !repairLift.IsUp)
            {
                SendCarToNext();
            }

            return;
        }

        // 3) Pas repair toestaan als lift echt boven is
        if (!CanRepair())
        {
            isRepairing = false;
            return;
        }

        isRepairing = true;
        repairProgress += Time.deltaTime;

        CarData carData = currentCar.GetComponent<CarData>();
        if (carData != null)
        {
            carData.SetState(CarState.Repairing);
        }

        if (repairProgress >= repairDuration)
        {
            FinishRepair();
        }
    }

    private void TryAssignFrontCar()
    {
        if (repairLine == null) return;

        GameObject frontCar = repairLine.GetFrontCar();

        if (frontCar != currentCar)
        {
            currentCar = frontCar;
            repairProgress = 0f;
            isRepairing = false;
            carOnLift = false;
            waitingToSendAfterLower = false;
        }
    }

    private bool CanRepair()
    {
        if (currentCar == null) return false;
        if (!playerPresence.IsPlayerInside) return false;
        if (!carOnLift) return false;

        // 👇 SUPER belangrijk: eerst lift helemaal boven
        if (repairLift == null) return false;
        if (repairLift.IsMoving) return false;
        if (!repairLift.IsUp) return false;

        return true;
    }

    private bool CanStartRepair()
    {
        if (repairLine == null) return false;
        if (repairLine.paintQueue == null) return false;

        return repairLine.paintQueue.HasSpace();
    }

    private void PutCarOnLift()
    {
        if (currentCar == null) return;

        CarMover mover = currentCar.GetComponent<CarMover>();
        if (mover != null)
        {
            mover.StopMoving();
        }

        // Snap exact op lift
        currentCar.transform.position = liftPlatform.position;
        currentCar.transform.rotation = liftPlatform.rotation;

        // Parent zodat hij meebeweegt
        currentCar.transform.SetParent(liftPlatform);

        carOnLift = true;
    }

    private void FinishRepair()
    {
        if (currentCar == null) return;

        CarData data = currentCar.GetComponent<CarData>();
        if (data != null)
        {
            data.MarkRepaired();
            data.SetState(CarState.Repaired);
        }

        isRepairing = false;
        repairProgress = 0f;

        // 👇 eerst omlaag
        repairLift.Lower();

        // 👇 daarna pas versturen als hij beneden is
        waitingToSendAfterLower = true;
    }

    private void SendCarToNext()
    {
        if (currentCar == null) return;

        // los van lift
        currentCar.transform.SetParent(null);

        // naar volgende line
        repairLine.CompleteFrontCarAndSendToNext();

        currentCar = null;
        repairProgress = 0f;
        isRepairing = false;
        carOnLift = false;
        waitingToSendAfterLower = false;
    }

    public float GetProgressNormalized()
    {
        if (!isRepairing || repairDuration <= 0f) return 0f;
        return Mathf.Clamp01(repairProgress / repairDuration);
    }
}
