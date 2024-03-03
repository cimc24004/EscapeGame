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
    public bool CollisionModeKey = false;
    private bool SaveMode = false;
    public bool LeaveFromSaveMode = false;
    public SavePlaceUiCanvas save_place_ui_canvas;
    public GameObject KeyAnimation;
    private AudioSource audio_source;
    private bool TriggerMode = false;
    private PlayerInput player_input;
    private bool audio_play_once = false;
    // Start is called before the first frame update
    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        player_input = GameController.GetComponent<PlayerInput>();
        scene_manager_script = GameController.GetComponent<SceneManagerScript>();
        this.SceneName = scene_manager_script.SceneNowName;
        this.PositionSave = this.transform.position;
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(TriggerMode){
            if (player_input.currentActionMap["DecideUIAction"].triggered)
            {
                if (!audio_play_once)
                {
                    audio_source.Play();
                }
                save_place_ui_canvas.Active(true);
                SaveMode = true;
            }
        }
        if (SaveMode){
            save_place_ui_canvas.Init(this);
            audio_play_once = true;
            if (LeaveFromSaveMode){
                save_place_ui_canvas.End();
                LeaveFromSaveMode = false;
                SaveMode = false;
            }
        }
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
