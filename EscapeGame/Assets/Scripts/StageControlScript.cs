using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using UnityEngine.Events;
using Sirenix.OdinInspector;
public class StageControlScript : SerializedMonoBehaviour{

    private StageControllerScript stage_controller;
    private GameControllerScript game_controller_script;
    private SceneManagerScript scene_manager;
    private string scene_name = "";
    public bool PositionSave = true;
    private GameObject MainCamera;
    private ChaseCameraToPlayer chase_camera_to_player;
    //public List<Dictionary<string, bool>> AlreadyPassedStage = new List<Dictionary<string, bool>>();
    public Dictionary<string, List<string>> AlreadySpokeWithStageName = new Dictionary<string, List<string>>();
    public List<string> AlreadyKilledBossStageName = new List<string>();
    public List<string> AlreadyKilledEnemyName = new List<string>();

    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        game_controller_script = this.gameObject.GetComponent<GameControllerScript>();
        scene_manager = this.gameObject.GetComponent<SceneManagerScript>();
        scene_name = SceneManager.GetActiveScene().name;
        MainCamera = Camera.main.gameObject;
        //Player = GameObject.FindWithTag("Player");

        chase_camera_to_player = MainCamera.GetComponent<ChaseCameraToPlayer>();
        //if(!AlreadyOpendedGameObjectNameWithStageName.ContainsKey(scene_name)){
        //    AlreadyOpendedGameObjectNameWithStageName.Add(scene_name, new List<string>());
        //}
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
        
        //追加系処理
        if (!AlreadySpokeWithStageName.ContainsKey(scene.name))
        {
            AlreadySpokeWithStageName.Add(scene.name, new List<string>());
        }

        //Stage刑の処理
        if (StageController != null)
        {
            stage_controller = StageController.GetComponent<StageControllerScript>();
            if (AlreadyKilledBossStageName.Contains(scene.name))
            {
                //もしボスがすでに倒されていたら、ボスを削除する。
                stage_controller.BossDestroy();
            }
        }
    }

}
