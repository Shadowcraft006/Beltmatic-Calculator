using UnityEngine;
using UnityEngine.UI;

public class NumberContainerUI : MonoBehaviour
{
    [SerializeField] private Button toggleButton;
    [SerializeField] private GameObject containerPanel;

    void Start()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleContainer);
        }
        if (containerPanel != null)
        {
            containerPanel.SetActive(false); // Start hidden
        }
    }

    private void ToggleContainer()
    {
        if (containerPanel != null)
        {
            SoundEffectManager.Instance.PlayClickSound();
            containerPanel.SetActive(!containerPanel.activeSelf);
        }
    }
}
