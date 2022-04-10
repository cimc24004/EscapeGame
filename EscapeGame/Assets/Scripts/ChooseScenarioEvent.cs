 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class ChooseScenarioEvent : SerializedMonoBehaviour
{
    public enum YesOrNo{
        Yes,
        No
    }
    public class Yes{
        public TableScenarioLists table_scenario;
        public bool ScenarioAddNextByManual;
        [ShowIf("ScenarioAddNextByManual")]
        public int TargetScenarioInformationKey;
    }
    public class No{
        public TableScenarioLists table_scenario;
        public bool ScenarioAddNextByManual;
        [ShowIf("ScenarioAddNextByManual")]
        public int TargetScenarioInformationKey;
    }
    public class Choose{
        public Yes yes_scenario;
        public No no_scenario;
    }


    //main 
    public Dictionary<int, Choose> ChooseDictionary = new Dictionary<int, Choose>();
    private ScenarioEvent scenario_event;
    private ScenarioInformations scenario_informations;
    // Start is called before the first frame update
    void Start()
    {
        scenario_event = this.gameObject.GetComponent<ScenarioEvent>();
        scenario_informations = this.gameObject.GetComponent<ScenarioInformations>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ScenarioSetToScenarioEvent(YesOrNo yes_or_no, int key){
        Debug.Log("YesOrNo: " + yes_or_no);
        Debug.Log("key: " + key);
        Debug.Log("ChooseDictionary[key].yes_scenario.table_scenarioYes: " + ChooseDictionary[key].yes_scenario.table_scenario);
        Debug.Log("ChooseDictionary[key].yes_scenario.TargetScenarioInformationKeyYes: " + ChooseDictionary[key].yes_scenario.TargetScenarioInformationKey);
        Debug.Log("ChooseDictionary[key].yes_scenario.table_scenarioNo: " + ChooseDictionary[key].no_scenario.table_scenario);
        Debug.Log("ChooseDictionary[key].yes_scenario.TargetScenarioInformationKeyNo: " + ChooseDictionary[key].no_scenario.TargetScenarioInformationKey);

        if(YesOrNo.Yes == yes_or_no){
            scenario_event.ScenarioSet(ChooseDictionary[key].yes_scenario.table_scenario, true);
            if(ChooseDictionary[key].yes_scenario.ScenarioAddNextByManual){
                scenario_event.ScenarioSet(scenario_informations.TableScenarioManualFindByKey(ChooseDictionary[key].yes_scenario.TargetScenarioInformationKey), true);
            }
        }else if(YesOrNo.No == yes_or_no){
            scenario_event.ScenarioSet(ChooseDictionary[key].no_scenario.table_scenario, true);
            if(ChooseDictionary[key].no_scenario.ScenarioAddNextByManual){
                scenario_event.ScenarioSet(scenario_informations.TableScenarioManualFindByKey(ChooseDictionary[key].no_scenario.TargetScenarioInformationKey), true);
            }
        }
    }

}
