using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneNameSetFromGameController : MonoBehaviour
{
    public enum SceneMoveMode
    {
        BeforeScene,
        HistoryScene
    }
    GameObject GameController;
    SceneManagerScript scene_manager_script;
    SceneMoveMode Scene_MoveMode;
    public int LastBeforeIndex;
    // Start is called before the first frame update
    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        scene_manager_script = GameController.GetComponent<SceneManagerScript>();
        if(Scene_MoveMode == SceneMoveMode.BeforeScene)
        {
            this.gameObject.GetComponent<SceneMoveScript>().SceneName = scene_manager_script.SceneBeforeHistroyName;
        }else if(Scene_MoveMode == SceneMoveMode.HistoryScene)
        {
            this.gameObject.GetComponent<SceneMoveScript>().SceneName = scene_manager_script.SceneHistroyName[scene_manager_script.SceneHistroyName.Count - LastBeforeIndex];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
