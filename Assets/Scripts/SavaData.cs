using System.Collections.Generic;
using UnityEngine;

public class SavaData 
{
    public List<OperatorEnum> availableOperators;
    public List<int> selectedNumbers;

    public SavaData()
    {
        availableOperators = OperatorButton.Instance.GetAvailableOperators();
        selectedNumbers = new List<int>(NumberGridManager.Instance.GetSelectedNumbers());
    }
}
