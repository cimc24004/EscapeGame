using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using UnityEngine.Events;
using Sirenix.OdinInspector;
public class StageControlScript : SerializedMonoBehaviour{

    StageControllerScript stage_controller;
    GameControllerScript game_controller_script;
    SceneManagerScript scene_manager;
    private string scene_name = "";
    public bool PositionSave = true;

    public List<Dictionary<string, bool>> AlreadyPassedStage = new List<Dictionary<string, bool>>();
    public Dictionary<string, List<string>> AlreadyOpendedGameObjectNameWithStageName = new Dictionary<string, List<string>>();
    public Dictionary<string, List<string>> AlreadySpokeWithStageName = new Dictionary<string, List<string>>();
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        game_controller_script = this.gameObject.GetComponent<GameControllerScript>();
        scene_manager = this.gameObject.GetComponent<SceneManagerScript>();
        scene_name = SceneManager.GetActiveScene().name;
        if(!AlreadyOpendedGameObjectNameWithStageName.ContainsKey(scene_name)){
            AlreadyOpendedGameObjectNameWithStageName.Add(scene_name, new List<string>());
        }
        if (!AlreadySpokeWithStageName.ContainsKey(scene_name))
        {
            AlreadySpokeWithStageName.Add(scene_name, new List<string>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode sceneMode){
        GameObject StageController = GameObject.FindWithTag("StageController");
        
        if(StageController != null){
            stage_controller = StageController.GetComponent<StageControllerScript>();
        }
        if(!AlreadyOpendedGameObjectNameWithStageName.ContainsKey(scene.name)){
            AlreadyOpendedGameObjectNameWithStageName.Add(scene.name, new List<string>());
        }
        if (!AlreadySpokeWithStageName.ContainsKey(scene.name))
        {
            AlreadySpokeWithStageName.Add(scene.name, new List<string>());
        }
        if(AlreadyPassedStage != null && StageController != null && stage_controller != null && stage_controller.stage_lists.Count != 0){
            foreach(Dictionary<string, bool> already_stage in AlreadyPassedStage){
                if(already_stage.ContainsKey(stage_controller.stage_lists[0]) && already_stage.ContainsKey(stage_controller.stage_lists[1])){
                    //一個目のStage名
                    stage_controller.AlreadyPassed = true;

                    stage_controller.DestroyGameObjects();
                    if(stage_controller.SceneLoadEventWithAlreadyPassed != null){
                        if(stage_controller.SceneLoadEventWithAlreadyPassed.Count != 0){
                            foreach(KeyValuePair<float, Dictionary<RightOrLeftOrBoth, UnityEvent>> key_value in stage_controller.SceneLoadEventWithAlreadyPassed){
                                if(this != null){
                                    StartCoroutine(stage_controller.InvokeTime(key_value.Key));
                                }
                            }
                        }
                    }  
                }
            }
        }
    }

}
