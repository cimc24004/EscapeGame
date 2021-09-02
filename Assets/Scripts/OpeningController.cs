using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using DG.Tweening;
public class OpeningController : MonoBehaviour
{
    public GameObject Player;

    float time = 0;

    float time_2 = 0;

    float time_6 = 0;

    public float AttackUpTime;

    public float LightingCreateTime;
    PlayerSwordManControllerScript player_sword_man_controller;

    PlayerMoveScript player_move;

    public float AttackTime;

    float time_3 = 0;
    
    float time_4 = 0;

    float time_5 = 0;

    float time_7 = 0;

    Animator Player_anim;

    public bool Move;

    public float PermitMoveTime;

    public float StartShakingTime;

    public float StartAttackTime;

    public float StopMoveTime;

    public float StopCameraTime;

    public float LightingWaitTime;

    
    public GameObject King;

    public GameObject LightingPrefab;

    public GameObject LightingSoundPrefab;

    public float LightingYPosition;

    public float SceneMoveTime;

    Animator king_anim;
    CameraShakeScript cameraShakeScript;
    CameraMoveOpening camera_move_opening;

    public GameObject EventCamera;
    bool once = false;

    bool stop_camera = false;

    public bool LightingCreateMode = true;

    GameObject EnvironmentsBGM;

    GameObject MainBGM;

    CanvasGroup canvas_group;
    // Start is called before the first frame update
    void Start()
    {
        EnvironmentsBGM = GameObject.FindWithTag("EnvironmentsBGM");
        MainBGM = GameObject.FindWithTag("MainBGM");
        player_move = Player.GetComponent<PlayerMoveScript>();
        player_sword_man_controller = Player.GetComponent<PlayerSwordManControllerScript>();
        king_anim = King.GetComponent<Animator>();
        Player_anim = Player.GetComponent<Animator>();
        camera_move_opening = EventCamera.GetComponent<CameraMoveOpening>();
        cameraShakeScript = EventCamera.GetComponent<CameraShakeScript>();
        StartCoroutine(cameraShakeScript.Shake(cameraShakeScript.duration,cameraShakeScript.magnitude));
        StartCoroutine(MoveChange(PermitMoveTime, true));
        
    }

    // Update is called once per frame
    void Update()
    {
        int r = Random.Range(1,3);
        time += Time.deltaTime;
        time_2 += Time.deltaTime;
        player_move.y = 0;
        if(Move){
            player_move.x = 1;
            player_move.speed = 1f;

            time_3 += Time.deltaTime;
            Player_anim.SetBool("Run", true);
            if(StartAttackTime < time_3)
            {
                player_sword_man_controller.AttackGoAndBigAttackStore();
                if(AttackTime < time_2){
                    Player_anim.SetTrigger("Attack" + r);
                    time_2 = 0;
                }
            }
            if(AttackUpTime < time){
                player_sword_man_controller.AttackUpAndBIgAttackStore();
                time = 0;
            }
            time_4 += Time.deltaTime;
            if(time_4 > StopMoveTime)
            {
                if(!once){
                    camera_move_opening.speed += 0.5f;
                    stop_camera = true;
                    once = true;
                }


                
                Move = false;
            }
        }else{
            player_move.x = 0;
            player_move.speed = 0f;
            time_2 = 0;
        }
        if(stop_camera){
            time_5 += Time.deltaTime;
            if(StopCameraTime < time_5){
                camera_move_opening.speed = 0;
                time_6 += Time.deltaTime;
                if(time_6 > LightingCreateTime){
                    king_anim.SetTrigger("MagicOn");
                    time_7 += Time.deltaTime;
                    if(LightingWaitTime < time_7 && LightingCreateMode){
                        GameObject Lighting = Instantiate(LightingPrefab, new Vector2(Player.transform.position.x, LightingYPosition), Quaternion.identity);
                        Instantiate(LightingSoundPrefab);
                        Lighting.GetComponent<LightingDownScript>().Attack = 1000000;
                        // StartCoroutine();
                        this.gameObject.GetComponent<SceneMoveScript>().SceneMove();
                        time_7 = 0;
                    }
                 
                }
            }

        }

    }

    public void FadeOutSound(){
        EnvironmentsBGM.GetComponent<AudioSource>().DOFade(0, 1);
        MainBGM.GetComponent<AudioSource>().DOFade(0, 1);
    }

    IEnumerator MoveChange(float time, bool move_mode){
        yield return new WaitForSeconds(time);
        Move = move_mode;
    }
}
