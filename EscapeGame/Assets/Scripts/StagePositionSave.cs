// using System.Numerics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.SceneManagement;
public class StagePositionSave : SerializedMonoBehaviour
{
    public Dictionary<string, Vector2> PositionSet = new Dictionary<string, Vector2>();
    public Dictionary<string, Vector2> MaxPositionCamera = new Dictionary<string, Vector2>();
    public Dictionary<string, Vector2> MinPositionCamera = new Dictionary<string, Vector2>();
    public Vector2 PlayerPosition;

    public Vector2 MaxPositionCameraNow;
    public Vector2 MinPositionCameraNow;
    

    GameObject DecidePositionObject;

    GameObject Player;

    GameObject MainCamera;

    ChaseCameraToPlayer chase_camera_to_player;

    float PlayerToMePlusOrMinus;

    SceneManagerScript scene_manager_script;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnLoaded;
        scene_manager_script = GameObject.FindWithTag("GameController").GetComponent<SceneManagerScript>();
    }
    void Awake(){
        Debug.Log("------------------fgewfikjfewjklfnsdlnfsdlfjwlejhwlrnjewlrjewoijrlw-");

    }
    // Update is called once per frame
    void Update()
    {
        if(SceneManager.GetActiveScene().name != "GameOver"){
            if(Player == null){
                Player = GameObject.FindWithTag("Player");
            }
            if(MainCamera == null){
                MainCamera = GameObject.FindWithTag("MainCamera");
                chase_camera_to_player = MainCamera.GetComponent<ChaseCameraToPlayer>();
            }
            if(this.transform.position.x - Player.transform.position.x > 0){
                PlayerToMePlusOrMinus = 1;
            }else{
                PlayerToMePlusOrMinus = -1;
            }
            PlayerPosition = Player.transform.position;
            MinPositionCameraNow = chase_camera_to_player.MinPosition;
            MaxPositionCameraNow = chase_camera_to_player.MaxPosition;
        }
    }


    public void OnSceneLoaded(Scene scene, LoadSceneMode mode){
        Debug.Log("SceneName-------------" + scene.name);
        Debug.Log("ContainsKey--- " + scene.name + " --s: " + PositionSet.ContainsKey(scene.name));
        Vector2 dictValue;
        if(scene.name != "GameOver" && scene_manager_script.SceneBeforeHistroyName != "GameOver"){
            Debug.Log("------------------faafaafa---------------");
            if(PositionSet.TryGetValue(key: scene.name, value: out dictValue) == true){
                Debug.Log("ContainsKey-----------------------SCene" + scene.name);
                DecidePositionObject = GameObject.FindWithTag("PositionDecideObject");
                if(DecidePositionObject == null){
                    Debug.LogError("DecidePositionObjectがないのは許されません");
                }
                Player = GameObject.FindWithTag("Player");
                
                GameObject SceneLoadMainCamera = Camera.main.gameObject;
                ChaseCameraToPlayer chase_camera_load_scene_player_script = SceneLoadMainCamera.GetComponent<ChaseCameraToPlayer>();

                //DecidePositionObject.transform.position = PositionSet[scene.name];
                //Player.transform.position = PositionSet[scene.name];

                chase_camera_load_scene_player_script.MaxPosition = MaxPositionCamera[scene.name];
                chase_camera_load_scene_player_script.MinPosition = MinPositionCamera[scene.name];
            }
        }
        // SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void OnSceneUnLoaded(Scene scene){
        Debug.Log("-----------------UNLOADED--------------------" + scene.name);

        if(PositionSet.ContainsKey(scene.name)){
            PositionSet.Remove(scene.name);
            MaxPositionCamera.Remove(scene.name);
            MinPositionCamera.Remove(scene.name);
        }

        PositionSet.Add(scene.name, new Vector2(PlayerPosition.x + (PlayerToMePlusOrMinus * 1), PlayerPosition.y));

        MaxPositionCamera.Add(scene.name, MaxPositionCameraNow);
        MinPositionCamera.Add(scene.name, MinPositionCameraNow);

        
        
        // SceneManager.sceneUnloaded -= OnSceneUnLoaded;
    }
}
