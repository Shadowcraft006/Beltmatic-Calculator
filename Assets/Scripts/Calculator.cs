using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

public class InputToInt : MonoBehaviour
{
    [SerializeField] private Button solveButton;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI resultText;
    private int inputNumber;
    private List<OperatorEnum> availableOperators = new List<OperatorEnum>();

    private void Start()
    {
        if (inputField != null)
        {
            inputField.onValueChanged.AddListener(OnInputChanged);
        }
        if (solveButton != null)
        {
            solveButton.onClick.AddListener(() =>
            {
                SoundEffectManager.Instance.PlayClickSound();
                string result = FindShortestExpression();
                resultText.text = result;
            });
        }
        OperatorButton.Instance.OnOperatorChanged += (sender, args) =>
        {
            availableOperators = OperatorButton.Instance.GetAvailableOperators();
        };
    }


    private void OnInputChanged(string input)
    {
        if (int.TryParse(input, out int result))
        {
            inputNumber = result;
            Debug.Log("Neuer int-Wert: " + inputNumber);
        }
        else
        {
            Debug.LogWarning("Eingabe ist keine gültige Zahl!");
        }
    }

    public string FindShortestExpression()
    {
        var queue = new Queue<(int value, string expr)>();
        var visited = new HashSet<int>();


        // Starte mit allen validNumbers
        foreach (var num in NumberGridManager.Instance.GetSelectedNumbers())
        {
            queue.Enqueue((num, num.ToString()));
            visited.Add(num);
            if (num == inputNumber) return num.ToString();
        }


        while (queue.Count > 0)
        {
            var (currentValue, currentExpr) = queue.Dequeue();


            foreach (var num in NumberGridManager.Instance.GetSelectedNumbers())
            {
                foreach (var op in availableOperators)
                {
                    int newValue;
                    string newExpr = $"{currentExpr} {OpToString(op)} {num}";


                    try
                    {
                        newValue = ApplyOperator(currentValue, num, op);
                    }
                    catch (DivideByZeroException)
                    {
                        continue; // Division durch 0 überspringen
                    }


                    if (newValue == inputNumber)
                    {
                        return newExpr;
                    }


                    if (!visited.Contains(newValue))
                    {
                        visited.Add(newValue);
                        queue.Enqueue((newValue, newExpr));
                    }
                }
            }
        }


        return "Kein Ausdruck gefunden";
    }


    private int ApplyOperator(int a, int b, OperatorEnum op)
    {
        return op switch
        {
            OperatorEnum.add => a + b,
            OperatorEnum.subtract => a - b,
            OperatorEnum.multiply => a * b,
            OperatorEnum.divide => b != 0 ? a / b : throw new DivideByZeroException(),
            OperatorEnum.power => (int)Math.Pow(a, b),
            _ => throw new NotImplementedException()
        };
    }


    private string OpToString(OperatorEnum op)
    {
        return op switch
        {
            OperatorEnum.add => "+",
            OperatorEnum.subtract => "-",
            OperatorEnum.multiply => "*",
            OperatorEnum.divide => "/",
            OperatorEnum.power => "^",
            _ => "?"
        };
    }
}
