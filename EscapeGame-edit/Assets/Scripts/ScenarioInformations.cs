using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class ScenarioInformations : SerializedMonoBehaviour
{
    [Header("手動で指定するシナリオリスト")]
    public Dictionary<int, TableScenarioLists> TableScenarioListByManual = new Dictionary<int,TableScenarioLists>();

    public TableScenarioLists TableScenarioManualFindByKey(int key){
        return TableScenarioListByManual[key];
    }
}
