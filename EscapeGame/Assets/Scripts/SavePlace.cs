using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class SavePlace : MonoBehaviour
{
    public Vector2 PositionSave;
    public string SceneName;
    private SceneManagerScript scene_manager_script;
    private GameObject GameController;
    private GameObject Player;
    private PlayerStatus player_status;
    private StatusSave status_save;
    public bool CollisionModeKey = false;
    private bool SaveMode = false;
    public bool LeaveFromSaveMode = false;
    public SavePlaceUiCanvas save_place_ui_canvas;
    private bool TriggerMode = false;
    private CharactorMovePermit player_move_permit;
    private PlayerInput player_input;
    private SimpleItemMenuScript simple_item_menu;
    // Start is called before the first frame update
    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        simple_item_menu = GameController.GetComponent<GameControllerScript>().simple_item_menu;
        Player = GameObject.FindWithTag("Player");
        player_status = Player.GetComponent<PlayerStatus>();
        scene_manager_script = GameController.GetComponent<SceneManagerScript>();
        this.SceneName = scene_manager_script.SceneNowName;
        this.PositionSave = this.transform.position;
        status_save = GameController.GetComponent<StatusSave>();
        player_move_permit = Player.GetComponent<CharactorMovePermit>();
        player_input = GameController.GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if(TriggerMode){
            if (player_input.currentActionMap["DecideUIAction"].triggered)
            {
                save_place_ui_canvas.Active(true);
                SaveMode = true;
            }
        }
        if (SaveMode){
            Debug.Log("SaveMode-------------------------");
            player_move_permit.StopGO();
            //LeaveFromSaveMode = true;
            save_place_ui_canvas.Init(this);
            simple_item_menu.ItemCount = 3;
            if (LeaveFromSaveMode){
                player_move_permit.MoveGO();
                LeaveFromSaveMode = false;
                SaveMode = false;
            }
        }
    }

    private void StatusRecover(){
        player_status.HP = player_status.MaxHP;
        player_status.SteminaRange = player_status.MaxStemina;
    }
    public void Save(){
        StatusRecover();
        status_save.Save();
        SaveMode = true;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player"){
            TriggerMode = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other){
        if(other.gameObject.tag == "Player"){
            TriggerMode = false;
        }
    }
}
