using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
[ExecuteInEditMode]
public class ScenarioAutoAddComponent : MonoBehaviour
{
    private ScenarioEvent s_e;
    private ScenarioInformations s_i;
    private ChooseScenarioEvent s_c;
    private ScenarioController scenario_controller;
    void Awake(){

    }
    void Start(){
        s_e = this.gameObject.GetComponent<ScenarioEvent>();
        s_i = this.gameObject.GetComponent<ScenarioInformations>();
        s_c = this.gameObject.GetComponent<ChooseScenarioEvent>();
        if(s_e == null){
            this.gameObject.AddComponent<ScenarioEvent>();

        }
        if(s_i == null){
            this.gameObject.AddComponent<ScenarioInformations>();
        }
        if(s_c == null){
            this.gameObject.AddComponent<ChooseScenarioEvent>();
        }
        DestroyImmediate(this.gameObject.GetComponent<ScenarioAutoAddComponent>());
    }
}
