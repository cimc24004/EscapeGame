using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class CharactorMovePermit : MonoBehaviour
{
    public UnityEvent Stop;

    public UnityEvent Move;
    
    AnimationNameManagerPlayerPro animation_name_manager;
    private Animator anim;

    private Rigidbody2D rigid;
    private bool stop_mode_once = false;
    private bool move_mode_once = false;
    public bool stop_mode = false;
    public bool move_mode = true;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        animation_name_manager = this.gameObject.GetComponent<AnimationNameManagerPlayerPro>();
        Stop.AddListener(() => {
            if(rigid != null){
                rigid.velocity = Vector2.zero;
            }
            //if(charactor_auto_move.animation_type == CharactorAutoMove.AnimationType.Int){
            //    anim.SetInteger(charactor_auto_move.AnimationMoveKey,charactor_auto_move.AnimationMoveStopInt);
            //}else if(charactor_auto_move.animation_type == CharactorAutoMove.AnimationType.Bool){
            //    if(charactor_auto_move.AnimationMoveKey != ""){
            //        anim.SetBool(charactor_auto_move.AnimationMoveKey, false);
            //    }
            //}
            if(animation_name_manager != null)
            {
                anim.SetBool(animation_name_manager.MoveAnimationKeyName, false);
            }
            move_mode = false;
        });
        Move.AddListener(() => {
            move_mode = true;
        });
    }

    // Update is called once per frame
    void Update()
    {
        if (!stop_mode)
        {
            if (!stop_mode_once)
            {
                MoveGO();
                stop_mode_once = true;
                move_mode_once = false;
            }
        }
        else
        {
            if (!move_mode_once) {
                StopGO();
                move_mode_once = true;
                stop_mode_once = false;
            }
        }
    }

    public void StopGO(){
        //anim.SetBool("Grounded", true);
        Stop.Invoke();
    }

    public void MoveGO(){
        Move.Invoke();
    }
}
