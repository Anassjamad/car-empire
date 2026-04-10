using UnityEngine;

public enum CarState
{
    WaitingForRepair,
    Repairing,
    Repaired,
    MovingToPaint,
    WaitingForPaint,
    Painting,
    Painted,
    ReadyToSell
}

[System.Serializable]
public class CarStateObjectVisual
{
    public CarState state;

    [Header("Objects To Enable")]
    public GameObject[] objectsToEnable;

    [Header("Objects To Disable")]
    public GameObject[] objectsToDisable;
}

public class CarData : MonoBehaviour
{
    public CarState currentState = CarState.WaitingForRepair;

    [Header("Paint Renderers (alleen body etc.)")]
    public Renderer[] paintRenderers;

    [Header("State Visual Setup")]
    public CarStateObjectVisual[] stateVisuals;

    [Header("Value")]
    public int baseValue = 100;
    public int repairBonus = 80;
    public int paintBonus = 70;

    [Header("Live Status")]
    [SerializeField] private bool hasBeenRepaired;
    [SerializeField] private bool hasBeenPainted;

    private void Start()
    {
        ApplyStateVisual();
    }

    public void SetState(CarState newState)
    {
        currentState = newState;
        ApplyStateVisual();
    }

    public void SetPaintColor(Color color)
    {
        if (paintRenderers == null || paintRenderers.Length == 0) return;

        foreach (Renderer r in paintRenderers)
        {
            if (r != null && r.material != null)
            {
                r.material.color = color;
            }
        }
    }

    public void MarkRepaired()
    {
        hasBeenRepaired = true;
    }

    public void MarkPainted()
    {
        hasBeenPainted = true;
    }

    public bool HasBeenRepaired => hasBeenRepaired;
    public bool HasBeenPainted => hasBeenPainted;

    public int GetCurrentSaleValue()
    {
        int value = baseValue;

        if (hasBeenRepaired)
            value += repairBonus;

        if (hasBeenPainted)
            value += paintBonus;

        return value;
    }

    private void ApplyStateVisual()
    {
        foreach (var visual in stateVisuals)
        {
            if (visual.state != currentState) continue;

            // AAN zetten
            if (visual.objectsToEnable != null)
            {
                foreach (GameObject obj in visual.objectsToEnable)
                {
                    if (obj != null)
                        obj.SetActive(true);
                }
            }

            // UIT zetten
            if (visual.objectsToDisable != null)
            {
                foreach (GameObject obj in visual.objectsToDisable)
                {
                    if (obj != null)
                        obj.SetActive(false);
                }
            }

            return;
        }
    }
}
