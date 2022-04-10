using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using UnityEngine.InputSystem;
public class MaxOrMinEvent : SerializedMonoBehaviour
{
    public Vector3 MineToPlayer;

    public UnityEvent RightIntoEvent;
    public UnityEvent LeftIntoEvent;

    public UnityEvent ExitEvent;
    public bool OnceMode = false;


    bool once = false;

    public bool KeyAction;

    public bool ColliderMode;

    [ShowIf("KeyAction")]
    public KeyCode KeyActionCode;
    [ShowIfGroup("KeyAction")]
    public bool KeyActionOnce;

    public bool IntoEventMode = true;
    public UnityEvent KeyActionEvent;
    // [HideInInspector]
    public bool key_action_once;

    GameControllerScript game_controller_script;
    private PlayerInput player_input;
    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        player_input = game_controller_script.gameObject.GetComponent<PlayerInput>();
        ColliderMode = false;
        KeyActionEvent.AddListener(() => {
            game_controller_script.PermitEscMenuOpen = false;
            game_controller_script.PermitTabMenuOpen = false;
        });
        Player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        MineToPlayer = Player.gameObject.transform.position - this.transform.position;
        if(ColliderMode && KeyAction && game_controller_script.PermitEvent){
            if(player_input.currentActionMap["DecideUIAction"].triggered)
            {
                if(KeyActionOnce){
                    if(key_action_once == false){
                        KeyActionEvent.Invoke();
                        key_action_once = true;
                    }
                }else{
                    KeyActionEvent.Invoke();
                }

            }
        }


    }


    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.tag == "Player" && IntoEventMode){
            // ExitEvent.Invoke();
            if((MineToPlayer.x > 0)){
                //Rightから入る
                LeftIntoEvent.Invoke();
                Debug.Log("Rightから入ってきたよおおおおおおお");
            }else if((MineToPlayer.x < 0)){
                //Leftから入る
                RightIntoEvent.Invoke();
                Debug.Log("Leftから入ってきたよおおおおおおお");
            }
            ColliderMode = true;
            key_action_once = false;
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player" && !IntoEventMode){
            // ExitEvent.Invoke();
            if((MineToPlayer.x > 0)){
                //Rightから入る
                LeftIntoEvent.Invoke();
                Debug.Log("Rightから入ってきたよおおおおおおお");
            }else if((MineToPlayer.x < 0)){
                //Leftから入る
                RightIntoEvent.Invoke();
                Debug.Log("Leftから入ってきたよおおおおおおお");
            }
            ColliderMode = false;
            key_action_once = false;
        }
        if(other.gameObject.tag == "Player" && IntoEventMode){
            ExitEvent.Invoke();
            ColliderMode = false;
        }
    }

    public void PlayerMoveControl(string select){
        GameObject Player = GameObject.FindWithTag("Player");
        string[] list = select.Split(' ');

        CharactorAutoMove charactor_auto_move = Player.GetComponent<CharactorAutoMove>();
        CharactorMovePermit charactor_permit_move = Player.GetComponent<CharactorMovePermit>();
        if(select == "auto_move_start_event"){
            charactor_auto_move.auto_move_start_event.Invoke();
        }else if(select == "auto_move_now_event"){
            charactor_auto_move.auto_move_now_event.Invoke();
        }else if(select == "auto_move_now_end"){
            charactor_auto_move.auto_move_end_event.Invoke();
        }else if(list[0] == "stop"){
            charactor_permit_move.StopGO();
            StartCoroutine(Coroutine.WaitByTime(int.Parse(list[1]), () => {
                charactor_permit_move.MoveGO();
            }));
        }else{
            Debug.LogWarning("そんな関数は見つからないよ！");
        }
    }

    public void key_action_once_change(bool change){
        key_action_once = change;
        Debug.Log(key_action_once);
    }
}
