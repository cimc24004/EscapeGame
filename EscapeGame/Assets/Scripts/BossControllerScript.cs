using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;
public class BossControllerScript : MonoBehaviour
{
    public GameObject MainCamera;
    public GameObject EventCamera;
    public GameObject Boss;
    private ChaseToBossEventCamera chase_to_event_boss_camera;
    private MainBGMScript main_bgm_script;

    public Color32 BackGroundChangeColor32;

    public bool Permit = true;

    private GameObject GameController;
    private GameObject Player;

    private GameControllerScript game_controller_script;

    private Rigidbody2D player_rigid;

    private Rigidbody2D boss_rigid;

    private Animator boss_animator;

    private BossControllerEvent boss_controller_event;

    // Start is called before the first frame update
    void Start()
    {
        // chase_to_event_boss_camera = EventCamera.GetComponent<ChaseToBossEventCamera>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        Player = GameObject.FindWithTag("Player");

        boss_rigid = Boss.GetComponent<Rigidbody2D>();
        boss_animator = Boss.GetComponent<Animator>();

        boss_controller_event = this.gameObject.GetComponent<BossControllerEvent>();
        MainCamera = GameObject.FindWithTag("MainCamera");

        Permit = false;
        player_rigid = Player.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // if (!Permit)
        // {
        //     return;
        // }
        // time += Time.deltaTime;

        // if(time > TimeEventCamera)
        // {
        //     if(!once){
        //         //解放！
        //         boss_controller_event.EventStart.Invoke();
        //         MainCamera.SetActive(true);
        //         EventCamera.SetActive(false);
        //         boss_controller_event.Wall_Show_or_Hide(BossControllerEvent.WallShowOrHide.Show);
        //         once = true;
        //         BossMovePositionMode = false;
        //         canvas_group.DOFade(1, 1).SetLink(this.gameObject);
        //     }
        // }
        // else
        // {
        //     BossMovePositionMode = true;
        //     MainCamera.SetActive(false);
        //     EventCamera.SetActive(true);
        //     boss_controller_event.Wall_Show_or_Hide(BossControllerEvent.WallShowOrHide.Hide);
        //     // player_rigid.velocity = Vector2.zero;
        // }

        // if(BossMovePositionMode){
        //     if(Vector2.Distance(Boss.transform.position, SimilarPlayerBossMovePosition) >= 1){
        //         boss_rigid.velocity = SimilarPlayerBossMovePosition - Boss.transform.position;
        //         boss_animator.SetInteger("AnimState", 1);
        //         boss_animator.SetBool("Grounded", true);

        //     }else{
        //         boss_rigid.velocity = Vector2.zero;
        //         boss_animator.SetInteger("AnimState", 0);
        //     }

        // }
    }

    // public void PermitChange(bool permit){
    //     this.Permit = permit;
    // }
}
