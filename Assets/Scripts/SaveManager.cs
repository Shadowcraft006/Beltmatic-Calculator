using UnityEngine;
using UnityEngine.UI;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private Button saveButton;

    private void Start()
    {
        if (saveButton != null)
        {
            saveButton.onClick.AddListener(SaveData);
        }
        LoadData();
    }

    private void SaveData()
    {
        SoundEffectManager.Instance.PlayClickSound();
        SavaData data = new SavaData();
        string json = JsonUtility.ToJson(data, true);
        string path = Application.persistentDataPath + "/saveData.json";
        System.IO.File.WriteAllText(path, json);
        Debug.Log("Daten gespeichert unter: " + path);
    }

    private async void LoadData()
    {
        string path = Application.persistentDataPath + "/saveData.json";
        if (System.IO.File.Exists(path))
        {
            string json = await System.IO.File.ReadAllTextAsync(path);
            SavaData data = JsonUtility.FromJson<SavaData>(json);

            OperatorButton.Instance.SetAvailableOperators(data.availableOperators);
            NumberGridManager.Instance.SetSelectedNumbers(data.selectedNumbers);

            Debug.Log("Daten geladen: " + json);
        }
        else
        {
            Debug.LogWarning("Keine gespeicherten Daten gefunden unter: " + path);
        }
    }
}
