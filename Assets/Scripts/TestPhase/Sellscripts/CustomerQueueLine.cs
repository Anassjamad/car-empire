using System.Collections.Generic;
using UnityEngine;

public class CustomerQueueLine : MonoBehaviour
{
    [Header("Queue Setup")]
    public Transform[] queuePoints;
    public Transform spawnPoint;
    public GameObject customerPrefab;

    [Header("Queue Settings")]
    public int startCustomerCount = 3;
    public int maxCustomersInLine = 5;

    private readonly List<GameObject> customersInLine = new List<GameObject>();

    public IReadOnlyList<GameObject> CustomersInLine => customersInLine;

    private void Start()
    {
        InitialSpawn();
    }

    private void InitialSpawn()
    {
        int amount = Mathf.Min(startCustomerCount, queuePoints.Length);

        for (int i = 0; i < amount; i++)
        {
            GameObject customer = SpawnCustomerAt(spawnPoint.position);
            customersInLine.Add(customer);
        }

        RefreshQueueTargets(true);
    }

    private GameObject SpawnCustomerAt(Vector3 position)
    {
        GameObject customer = Instantiate(customerPrefab, position, Quaternion.identity);
        return customer;
    }

    public GameObject GetFrontCustomer()
    {
        if (customersInLine.Count == 0) return null;
        return customersInLine[0];
    }

    public bool HasFrontCustomer()
    {
        return customersInLine.Count > 0;
    }

    public GameObject CompleteFrontCustomer()
    {
        if (customersInLine.Count == 0) return null;

        GameObject customer = customersInLine[0];
        customersInLine.RemoveAt(0);

        RefreshQueueTargets(false);
        SpawnNewCustomerIfNeeded();

        return customer;
    }

    private void SpawnNewCustomerIfNeeded()
    {
        if (customersInLine.Count >= maxCustomersInLine) return;
        if (customersInLine.Count >= queuePoints.Length) return;

        GameObject newCustomer = SpawnCustomerAt(spawnPoint.position);
        customersInLine.Add(newCustomer);

        RefreshQueueTargets(false);
    }

    public void RefreshQueueTargets(bool snapInstantly = false)
    {
        for (int i = 0; i < customersInLine.Count; i++)
        {
            if (i >= queuePoints.Length) break;

            GameObject customer = customersInLine[i];
            if (customer == null) continue;

            CustomerMover mover = customer.GetComponent<CustomerMover>();
            if (mover == null) continue;

            if (snapInstantly)
            {
                customer.transform.position = queuePoints[i].position;

                Vector3 forward = queuePoints[i].forward;
                if (forward != Vector3.zero)
                    customer.transform.rotation = Quaternion.LookRotation(forward);
            }
            else
            {
                mover.MoveTo(queuePoints[i]);
            }
        }
    }

    public bool IsFrontCustomerAtFrontPoint(float maxDistance = 0.15f)
    {
        if (customersInLine.Count == 0 || queuePoints.Length == 0) return false;

        GameObject frontCustomer = customersInLine[0];
        if (frontCustomer == null) return false;

        float dist = Vector3.Distance(frontCustomer.transform.position, queuePoints[0].position);
        return dist <= maxDistance;
    }
}