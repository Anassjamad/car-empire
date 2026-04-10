using System.Text;
using UnityEngine;

public class GameplayShowcaseOverlay : MonoBehaviour
{
    private static GameplayShowcaseOverlay instance;

    private bool showOverlay = true;
    private bool compactMode;

    private GUIStyle panelStyle;
    private GUIStyle headerStyle;
    private GUIStyle sectionStyle;
    private GUIStyle bodyStyle;
    private GUIStyle buttonStyle;

    private CarQueueLine repairQueue;
    private PaintQueueLine paintQueue;
    private SellQueueLine sellQueue;
    private CustomerQueueLine customerQueue;
    private RepairStation repairStation;
    private PaintStation paintStation;
    private SellStation sellStation;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureOverlayExists()
    {
        if (instance != null) return;

        GameObject overlayObject = new GameObject("GameplayShowcaseOverlay");
        instance = overlayObject.AddComponent<GameplayShowcaseOverlay>();
        DontDestroyOnLoad(overlayObject);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
            showOverlay = !showOverlay;

        if (Input.GetKeyDown(KeyCode.F2))
            compactMode = !compactMode;
    }

    private void OnGUI()
    {
        EnsureStyles();

        DrawTopBar();

        if (!showOverlay)
            return;

        RefreshReferencesIfNeeded();

        Rect panelRect = compactMode
            ? new Rect(20f, 60f, 500f, 320f)
            : new Rect(20f, 60f, 620f, 660f);

        GUILayout.BeginArea(panelRect, panelStyle);
        GUILayout.Label("Car Empire Showcase", headerStyle);
        GUILayout.Label("F1 verbergt dit scherm, F2 wisselt tussen compact en volledig.", bodyStyle);

        DrawLiveDashboard();

        if (!compactMode)
        {
            DrawSoftwareChoiceSection();
            DrawManagementSection();
            DrawDevelopmentPlanSection();
        }

        GUILayout.EndArea();
    }

    private void DrawTopBar()
    {
        Rect barRect = new Rect(Screen.width - 230f, 15f, 210f, 36f);
        GUILayout.BeginArea(barRect);
        GUILayout.BeginHorizontal();

        if (GUILayout.Button(showOverlay ? "Verberg rubric" : "Toon rubric", buttonStyle, GUILayout.Height(32f)))
            showOverlay = !showOverlay;

        if (showOverlay && GUILayout.Button(compactMode ? "Volledig" : "Compact", buttonStyle, GUILayout.Height(32f)))
            compactMode = !compactMode;

        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    private void DrawLiveDashboard()
    {
        GUILayout.Space(8f);
        GUILayout.Label("Live beheersdashboard", sectionStyle);
        GUILayout.Label(BuildLiveDashboardText(), bodyStyle);
    }

    private void DrawSoftwareChoiceSection()
    {
        GUILayout.Space(12f);
        GUILayout.Label("1. Keuze voor software en techniek", sectionStyle);
        GUILayout.Label(
            "Deze game gebruikt Unity met C# en een component-based aanpak. Dat is relevant omdat de gameplay bestaat uit realtime interactie, 3D-objecten, wachtrijen, animaties en snelle iteratie in de editor. " +
            "Unity biedt hiervoor direct scene-management, physics, prefab-workflows en makkelijke koppeling tussen scripts en levelobjecten.\n\n" +
            "Alternatieven zijn bijvoorbeeld Unreal Engine of Godot. Unreal is krachtig voor high-end visuals, maar voor een compacte managementsim met snelle prototypecycli is Unity lichter en sneller inzetbaar. " +
            "Godot is open source en flexibel, maar heeft minder ingebouwde workflow-ondersteuning voor teams die al met Unity-assets, mobile builds en bestaande C#-kennis werken.",
            bodyStyle);
    }

    private void DrawManagementSection()
    {
        GUILayout.Space(12f);
        GUILayout.Label("2. Meerwaarde van beheersing", sectionStyle);
        GUILayout.Label(
            "De meerwaarde van deze techniek wordt zichtbaar in de manier waarop de game beheersbaar blijft. Elke auto heeft een eigen statusmodel, de stations werken met duidelijke regels en de overlay laat live zien wat er in elke stap gebeurt. " +
            "Daardoor kun je knelpunten vinden, wachtrijen analyseren en opbrengst vergelijken.\n\n" +
            "Dit sluit aan op de beroepspraktijk: ook in echte softwareprojecten wil je processen meetbaar maken, fouten vroeg signaleren en snel kunnen aanpassen zonder het hele systeem opnieuw te bouwen.",
            bodyStyle);
    }

    private void DrawDevelopmentPlanSection()
    {
        GUILayout.Space(12f);
        GUILayout.Label("3. Ontwerp- en ontwikkelplan", sectionStyle);
        GUILayout.Label(
            "Het eindproduct is opgebouwd als een keten van losse modules: intake van auto's, reparatie op de lift, spuiten in de booth en verkoop aan klanten. " +
            "Die opzet toont beheersing van programmeertechniek, omdat elke stap een eigen verantwoordelijkheid heeft en toch samenwerkt via gedeelde data en queue-logica.\n\n" +
            "Ontwikkelstappen:\n" +
            "1. Basis movement en wachtrijen maken.\n" +
            "2. Auto-statussen koppelen aan repair, paint en sell stations.\n" +
            "3. Geld en waardeberekening toevoegen.\n" +
            "4. Live dashboard en rubric-overlay tonen om ontwerpkeuzes en beheer inzichtelijk te maken.\n" +
            "5. Verder uitbreiden met upgrades, meerdere werkplekken en extra KPI's.",
            bodyStyle);
    }

    private string BuildLiveDashboardText()
    {
        var builder = new StringBuilder();

        int repairCount = repairQueue != null ? repairQueue.CarsInLine.Count : 0;
        int paintCount = paintQueue != null ? paintQueue.CarsInLine.Count : 0;
        int sellCount = sellQueue != null ? sellQueue.CarsInLine.Count : 0;
        int customerCount = customerQueue != null ? customerQueue.CustomersInLine.Count : 0;
        int money = MoneyManager.Instance != null ? MoneyManager.Instance.Money : 0;
        int readyValue = CalculateReadyForSaleValue();

        builder.AppendLine($"Geld: {money}");
        builder.AppendLine($"Repair queue: {repairCount} auto's");
        builder.AppendLine($"Paint queue: {paintCount} auto's");
        builder.AppendLine($"Verkoopvoorraad: {sellCount} auto's");
        builder.AppendLine($"Wachtende klanten: {customerCount}");
        builder.AppendLine($"Totale verkoopwaarde huidige voorraad: {readyValue}");
        builder.AppendLine($"Repair voortgang: {GetProgressPercent(repairStation != null ? repairStation.GetProgressNormalized() : 0f)}");
        builder.AppendLine($"Paint voortgang: {GetProgressPercent(paintStation != null ? paintStation.GetProgressNormalized() : 0f)}");
        builder.AppendLine($"Sell voortgang: {GetProgressPercent(sellStation != null ? sellStation.GetProgressNormalized() : 0f)}");
        builder.AppendLine();
        builder.Append("Deze live data onderbouwt waarom de gekozen software en techniek geschikt zijn: de speler en ontwikkelaar houden direct overzicht op status, doorstroming en opbrengst.");

        return builder.ToString();
    }

    private int CalculateReadyForSaleValue()
    {
        if (sellQueue == null)
            return 0;

        int total = 0;
        foreach (GameObject car in sellQueue.CarsInLine)
        {
            if (car == null) continue;

            CarData data = car.GetComponent<CarData>();
            if (data == null) continue;

            total += data.GetCurrentSaleValue();
        }

        return total;
    }

    private string GetProgressPercent(float progress)
    {
        return Mathf.RoundToInt(Mathf.Clamp01(progress) * 100f) + "%";
    }

    private void RefreshReferencesIfNeeded()
    {
        if (repairQueue == null) repairQueue = FindObjectOfType<CarQueueLine>();
        if (paintQueue == null) paintQueue = FindObjectOfType<PaintQueueLine>();
        if (sellQueue == null) sellQueue = FindObjectOfType<SellQueueLine>();
        if (customerQueue == null) customerQueue = FindObjectOfType<CustomerQueueLine>();
        if (repairStation == null) repairStation = FindObjectOfType<RepairStation>();
        if (paintStation == null) paintStation = FindObjectOfType<PaintStation>();
        if (sellStation == null) sellStation = FindObjectOfType<SellStation>();
    }

    private void EnsureStyles()
    {
        if (panelStyle != null)
            return;

        panelStyle = new GUIStyle(GUI.skin.box)
        {
            padding = new RectOffset(16, 16, 16, 16),
            alignment = TextAnchor.UpperLeft,
            fontSize = 14
        };

        headerStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 24,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            normal = { textColor = Color.white }
        };

        sectionStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            normal = { textColor = new Color(1f, 0.82f, 0.35f) }
        };

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            wordWrap = true,
            richText = false,
            normal = { textColor = Color.white }
        };

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold
        };
    }
}
