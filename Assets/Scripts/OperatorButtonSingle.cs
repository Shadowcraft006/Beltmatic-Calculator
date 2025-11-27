using UnityEngine.UI;
using UnityEngine;

public class OperatorButtonSingle : MonoBehaviour
{

    private bool isActive;
    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Start()
    {
        UpdateVisual();
    }

    public void Click()
    {
        SetActive(!isActive);
    }

    public void SetActive(bool active)
    {
        isActive = active;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        float activeAlpha = 1f;
        float inactiveAlpha = 0.5f;

        Color tempColor = image.color;
        tempColor.a = isActive ? activeAlpha : inactiveAlpha;
        image.color = tempColor;
    }

    public bool IsActive()
    {
        return isActive;
    }
}
