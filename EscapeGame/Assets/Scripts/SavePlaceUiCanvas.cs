using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class SavePlaceUiCanvas : MonoBehaviour
{
    public GameObject SavePlaceUI;
    public GameObject AlreadySavedUI;
    private GameObject GameController;
    private GameObject Player;
    private CharactorMovePermit player_move_permit;
    private PlayerInput player_input;
    private StatusSave status_save;
    private bool AlreadySavedUIDisplayMode = false;
    public SavePlace save_place;
    public Text ItemCountText;
    private GameControllerScript game_controller_script;
    // Start is called before the first frame update
    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        Player = GameObject.FindWithTag("Player");
        player_input = GameController.GetComponent<PlayerInput>();
        status_save = GameController.GetComponent<StatusSave>();
        player_move_permit = Player.GetComponent<CharactorMovePermit>();
        game_controller_script = GameController.GetComponent<GameControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AlreadySavedUIDisplayMode)
        {
            if (player_input.currentActionMap["Attack"].triggered)
            {
                //セーブUIを閉じるときに実行する。
                AlreadySavedUI.SetActive(false);
                AlreadySavedUIDisplayMode = false;
            }
        }
    }
    public void Init(SavePlace _save_place)
    {
        this.save_place = _save_place;
    }
    public void Active(bool _active)
    {
        SavePlaceUI.SetActive(_active);
        if(_active == false)
        {
            this.save_place.LeaveFromSaveMode = true;
        }
    }
    public void Save()
    {
        AlreadySavedUIDisplayMode = true;
        AlreadySavedUI.SetActive(true);
        status_save.Save();
    }
}
