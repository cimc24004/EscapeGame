using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class If_Player_Teleport : MonoBehaviour
{
    private GameObject PositionDecide;
    private GameObject GameController;
    private SceneManagerScript scene_manager_script;
    private GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        PositionDecide = PositionDecideScript.position_decide.gameObject;
        scene_manager_script = GameController.GetComponent<SceneManagerScript>();
        if(scene_manager_script.TargetMoveVectorObjectName != null)
        {
            if (scene_manager_script.TargetMoveVectorObjectName == this.gameObject.name)
            {
                Debug.Log("àÍívÇµÇ‹ÇµÇΩÅI");
                Player = GameObject.FindWithTag("Player");
                //scene_manager_script.TargetMoveVectorObjectName = null;
                PositionDecide.transform.position = this.transform.position;
                Player.transform.position = this.transform.position;
            }
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
