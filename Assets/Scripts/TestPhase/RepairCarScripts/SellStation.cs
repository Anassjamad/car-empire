using UnityEngine;

public class SellStation : MonoBehaviour
{
    [Header("References")]
    public SellQueueLine sellQueue;
    public CustomerQueueLine customerQueue;
    public PlayerPresence playerPresence;

    [Header("Sell Settings")]
    public float sellTime = 1.5f;

    private float timer;
    private GameObject currentCar;
    private GameObject currentCustomer;

    private bool isSelling = false;
    private bool waitingForCustomerWalk = false;

    private void Update()
    {
        currentCar = sellQueue != null ? sellQueue.GetFirstCar() : null;
        currentCustomer = customerQueue != null ? customerQueue.GetFrontCustomer() : null;

        if (waitingForCustomerWalk) return;

        if (!CanSell())
        {
            isSelling = false;
            timer = 0f;
            return;
        }

        isSelling = true;
        timer += Time.deltaTime;

        if (timer >= sellTime)
        {
            SellCar();
        }
    }

    private bool CanSell()
    {
        if (currentCar == null) return false;
        if (currentCustomer == null) return false;
        if (!playerPresence.IsPlayerInside) return false;

        return true;
    }

    private void SellCar()
    {
        if (currentCar == null || currentCustomer == null) return;

        CarData data = currentCar.GetComponent<CarData>();
        int value = 100;

        if (data != null)
        {
            value = data.GetCurrentSaleValue();
        }

        if (MoneyManager.Instance != null)
        {
            MoneyManager.Instance.AddMoney(value);
        }

        GameObject soldCar = sellQueue.CompleteFirstCar();
        GameObject buyingCustomer = customerQueue.CompleteFrontCustomer();

        if (soldCar == null || buyingCustomer == null)
        {
            timer = 0f;
            isSelling = false;
            return;
        }

        waitingForCustomerWalk = true;
        isSelling = false;
        timer = 0f;

        // 👇 klant loopt direct naar de auto zelf
        CustomerMover mover = buyingCustomer.GetComponent<CustomerMover>();
        if (mover != null)
        {
            Transform tempTarget = CreateTempTargetAtCar(soldCar.transform.position);

            mover.MoveTo(tempTarget, () =>
            {
                Destroy(tempTarget.gameObject);
                FinishCustomerPickup(soldCar, buyingCustomer);
            });
        }
        else
        {
            FinishCustomerPickup(soldCar, buyingCustomer);
        }
    }

    private Transform CreateTempTargetAtCar(Vector3 carPosition)
    {
        GameObject temp = new GameObject("CustomerCarTarget");
        temp.transform.position = carPosition + new Vector3(1.2f, 0f, 0f); // beetje naast auto
        return temp.transform;
    }

    private void FinishCustomerPickup(GameObject soldCar, GameObject customer)
    {
        if (soldCar != null)
            Destroy(soldCar);

        if (customer != null)
            Destroy(customer);

        waitingForCustomerWalk = false;
    }

    public float GetProgressNormalized()
    {
        if (!isSelling || sellTime <= 0f) return 0f;
        return Mathf.Clamp01(timer / sellTime);
    }
}
