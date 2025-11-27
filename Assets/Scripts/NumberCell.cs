using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NumberCell : MonoBehaviour
{
    [Header("UI refs")]
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Button button;
    [SerializeField] private GameObject outlineObject;

    NumberGridManager manager;
    int number;

    public int Number => number;

    // Wird vom Manager beim Erstellen aufgerufen
    public void Initialize(NumberGridManager mgr)
    {
        manager = mgr;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClicked);
    }

    public void SetNumber(int n)
    {
        number = n;
        if (label != null) label.text = n.ToString();
    }

    public void SetSelected(bool selected)
    {
        if (outlineObject != null) outlineObject.SetActive(selected);
    }

    void OnClicked()
    {
        manager?.OnCellClicked(this);
    }
}
