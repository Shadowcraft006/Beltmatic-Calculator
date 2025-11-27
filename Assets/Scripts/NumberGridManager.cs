using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NumberGridManager : MonoBehaviour
{

    public static NumberGridManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;        // das Scroll View (Drag & Drop)
    [SerializeField] private RectTransform viewport;       // normalerweise scrollRect.viewport
    [SerializeField] private RectTransform content;        // scrollRect.content
    [SerializeField] private GameObject cellPrefab;        // NumberCell prefab

    [Header("Layout")]
    public int columns = 5;
    public float spacingX = 10f;
    public float spacingY = 10f;
    public int paddingLeft = 10;
    public int paddingTop = 10;
    public int paddingRight = 10;
    public int paddingBottom = 10;

    [Header("Pooling / Infinite settings")]
    public int initialRows = 200;    // wie viele Reihen zu Beginn vorhanden sind
    public int bufferRows = 2;       // zusätzliche Reihen über/unter Viewport
    public int extendRows = 100;     // um wieviel Reihen erweitern, wenn Bedarf besteht

    // intern
    private float cellWidth;
    private float cellHeight;
    private int totalRows;
    private int poolSize;
    private List<NumberCell> pool = new List<NumberCell>();
    private HashSet<int> selectedNumbers = new HashSet<int>();
    private int firstVisibleRow = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Sicherstellen, dass Layout-Daten aktuell sind
        Canvas.ForceUpdateCanvases();

        if (scrollRect == null) scrollRect = GetComponentInChildren<ScrollRect>();
        if (viewport == null) viewport = scrollRect.viewport;
        if (content == null) content = scrollRect.content;

        // Zellhöhe aus Prefab holen (falls gesetzt)
        RectTransform prefabRect = cellPrefab.GetComponent<RectTransform>();
        cellHeight = prefabRect.sizeDelta.y;

        // Zellenbreite so berechnen, dass 5 Spalten in die Viewport-Breite passen
        float totalSpacingX = spacingX * (columns - 1) + paddingLeft + paddingRight;
        cellWidth = (viewport.rect.width - totalSpacingX) / columns;
        if (cellWidth <= 0) cellWidth = prefabRect.sizeDelta.x;

        totalRows = initialRows;
        UpdateContentSize();
        CreatePool();

        // Scroll-Event abonnieren
        scrollRect.onValueChanged.AddListener(_ => UpdateVisible());

        // Erster Update
        UpdateVisible();
    }

    void UpdateContentSize()
    {
        float height = paddingTop + paddingBottom + totalRows * cellHeight + (totalRows - 1) * spacingY;
        // Breite beibehalten, nur Höhe anpassen
        content.sizeDelta = new Vector2(content.sizeDelta.x == 0 ? viewport.rect.width : content.sizeDelta.x, height);
        content.pivot = new Vector2(0, 1);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(0, 1);
    }

    void CreatePool()
    {
        int visibleRows = Mathf.CeilToInt((viewport.rect.height - paddingTop - paddingBottom) / (cellHeight + spacingY));
        visibleRows = Mathf.Max(visibleRows, 1);
        poolSize = (visibleRows + bufferRows) * columns;

        // Pool anlegen
        for (int i = 0; i < poolSize; i++)
        {
            GameObject go = Instantiate(cellPrefab, content);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(cellWidth, cellHeight);
            NumberCell cell = go.GetComponent<NumberCell>();
            cell.Initialize(this);
            pool.Add(cell);
        }
    }

    void UpdateVisible()
    {
        Canvas.ForceUpdateCanvases();

        float scrollY = content.anchoredPosition.y; // y-Betrag von oben
        float rowHeight = cellHeight + spacingY;
        int newFirstVisibleRow = Mathf.FloorToInt(scrollY / rowHeight);
        newFirstVisibleRow = Mathf.Max(newFirstVisibleRow, 0);

        // Update nur wenn sich Row ändert (schont CPU)
        if (newFirstVisibleRow == firstVisibleRow) return;
        firstVisibleRow = newFirstVisibleRow;

        int startIndex = firstVisibleRow * columns;

        for (int i = 0; i < poolSize; i++)
        {
            int index = startIndex + i;               // 0-basiert
            int row = index / columns;
            int col = index % columns;

            if (row >= totalRows)
            {
                pool[i].gameObject.SetActive(false);
                continue;
            }

            pool[i].gameObject.SetActive(true);
            RectTransform rt = pool[i].GetComponent<RectTransform>();

            float x = paddingLeft + col * (cellWidth + spacingX);
            float y = -(paddingTop + row * (cellHeight + spacingY)); // negativ, weil pivot top
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(cellWidth, cellHeight);

            int displayNumber = index + 1; // deine Zahlen starten bei 1
            pool[i].SetNumber(displayNumber);
            pool[i].SetSelected(selectedNumbers.Contains(displayNumber));
        }

        // dynamisch erweitern, falls nahe am Ende gescrollt wird
        int visibleRows = Mathf.CeilToInt((viewport.rect.height - paddingTop - paddingBottom) / (cellHeight + spacingY));
        int lastVisibleRow = firstVisibleRow + visibleRows + bufferRows;
        if (lastVisibleRow >= totalRows - extendRows / 2)
        {
            totalRows += extendRows;
            UpdateContentSize();
        }
    }

    // Wird von der Zelle aufgerufen, wenn geklickt wurde
    public void OnCellClicked(NumberCell cell)
    {
        int num = cell.Number;
        if (selectedNumbers.Contains(num))
        {
            selectedNumbers.Remove(num);
            cell.SetSelected(false);
        }
        else
        {
            selectedNumbers.Add(num);
            cell.SetSelected(true);
        }
    }

    //Liste abrufen
    public List<int> GetSelectedNumbers()
    {
        return new List<int>(selectedNumbers);
    }

    // Liste setzen
    public void SetSelectedNumbers(List<int> numbers)
    {
        selectedNumbers = new HashSet<int>(numbers);

        // Nur sichtbare Zellen aktualisieren
        foreach (var cell in pool)
        {
            int displayNumber = cell.Number;
            cell.SetSelected(selectedNumbers.Contains(displayNumber));
        }
    }


}
