using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OperatorButton : MonoBehaviour
{
    public static OperatorButton Instance { get; private set; }

    public event EventHandler OnOperatorChanged;

    [SerializeField] private Button adderButton;
    [SerializeField] private Button subtractorButton;
    [SerializeField] private Button multiplierButton;
    [SerializeField] private Button dividerButton;
    [SerializeField] private Button powerButton;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        adderButton.onClick.AddListener(() =>
        {
            SoundEffectManager.Instance.PlayClickSound();
            adderButton.GetComponent<OperatorButtonSingle>().Click();
            OnOperatorChanged?.Invoke(this, EventArgs.Empty);
        });

        subtractorButton.onClick.AddListener(() =>
        {
            SoundEffectManager.Instance.PlayClickSound();
            subtractorButton.GetComponent<OperatorButtonSingle>().Click();
            OnOperatorChanged?.Invoke(this, EventArgs.Empty);
        });

        multiplierButton.onClick.AddListener(() =>
        {
            SoundEffectManager.Instance.PlayClickSound();
            multiplierButton.GetComponent<OperatorButtonSingle>().Click();
            OnOperatorChanged?.Invoke(this, EventArgs.Empty);
        });

        dividerButton.onClick.AddListener(() =>
        {
            SoundEffectManager.Instance.PlayClickSound();
            dividerButton.GetComponent<OperatorButtonSingle>().Click();
            OnOperatorChanged?.Invoke(this, EventArgs.Empty);
        });

        powerButton.onClick.AddListener(() =>
        {
            SoundEffectManager.Instance.PlayClickSound();
            powerButton.GetComponent<OperatorButtonSingle>().Click();
            OnOperatorChanged?.Invoke(this, EventArgs.Empty);
        });

    }

    // Methode um eine Liste der verfügbaren Operatoren zu bekommen
    public List<OperatorEnum> GetAvailableOperators()
    {
        List<OperatorEnum> avayableOperators = new List<OperatorEnum>();
        if (adderButton.GetComponent<OperatorButtonSingle>().IsActive())
            avayableOperators.Add(OperatorEnum.add);
        if (subtractorButton.GetComponent<OperatorButtonSingle>().IsActive())
            avayableOperators.Add(OperatorEnum.subtract);
        if (multiplierButton.GetComponent<OperatorButtonSingle>().IsActive())
            avayableOperators.Add(OperatorEnum.multiply);
        if (dividerButton.GetComponent<OperatorButtonSingle>().IsActive())
            avayableOperators.Add(OperatorEnum.divide);
        if (powerButton.GetComponent<OperatorButtonSingle>().IsActive())
            avayableOperators.Add(OperatorEnum.power);

        return avayableOperators;
    }

    public void SetAvailableOperators(List<OperatorEnum> operators)
    {
        adderButton.GetComponent<OperatorButtonSingle>().SetActive(operators.Contains(OperatorEnum.add));
        subtractorButton.GetComponent<OperatorButtonSingle>().SetActive(operators.Contains(OperatorEnum.subtract));
        multiplierButton.GetComponent<OperatorButtonSingle>().SetActive(operators.Contains(OperatorEnum.multiply));
        dividerButton.GetComponent<OperatorButtonSingle>().SetActive(operators.Contains(OperatorEnum.divide));
        powerButton.GetComponent<OperatorButtonSingle>().SetActive(operators.Contains(OperatorEnum.power));

        OnOperatorChanged?.Invoke(this, EventArgs.Empty);
    }

}
