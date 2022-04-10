using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using Sirenix.OdinInspector;
public class CharactorAutoMove : SerializedMonoBehaviour
{
    public enum AnimationType{
        Int,
        Bool
    }
    public UnityEvent auto_move_end_event;


    public UnityEvent auto_move_start_event;

    public UnityEvent auto_move_now_event;

    public bool MovePositionByVector2;

    [ShowIf("MovePositionByVector2")]
    public Vector3 TargetMovePosition;
    [HideIf("MovePositionByVector2")]
    public GameObject TargetObjectPosition;
    Animator anim;

    Tweener tweener;

    public AnimationType animation_type;

    [ShowIf("animation_type", AnimationType.Int)]
    public int AnimationMoveInt;
    [ShowIf("animation_type", AnimationType.Int)]
    public int AnimationMoveStopInt;

    [ShowIf("animation_type", AnimationType.Int)]
    public string AnimationMoveKey;


    [ShowIf("animation_type", AnimationType.Bool)]
    public string MoveAnimationName;

    public float MoveSpeed;

    Rigidbody2D rigid;

    public float MoveCompleteToStopDuration;

    public bool HavingAnimator = true;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if(tweener != null){
            if(tweener.IsPlaying()){
                auto_move_now_event.Invoke();
                if (HavingAnimator)
                {
                    if (animation_type == AnimationType.Bool)
                    {
                        anim.SetBool(MoveAnimationName, true);
                    }
                    else
                    {
                        anim.SetInteger(AnimationMoveKey, AnimationMoveInt);
                    }
                }

            }
        }

    }
    public void SpeedChange(float speed){
        MoveSpeed = speed;
    }
    public void Move(bool MovePositionByVector2)
    {
        if (HavingAnimator)
        {
            rigid.velocity = Vector2.down * 2;
            anim.SetBool("Grounded", true);
        }

        auto_move_start_event.Invoke();
        Vector3 TargetPosition = Vector3.zero;
        if (MovePositionByVector2)
        {
            TargetPosition = TargetMovePosition;
            this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, TargetMovePosition.z);
        }
        else
        {
            TargetPosition = TargetObjectPosition.transform.position;
        }
        tweener = this.gameObject.transform.DOMove(TargetPosition, MoveSpeed).SetEase(Ease.Linear).SetLink(this.gameObject)
        .SetLink(this.gameObject).OnComplete(() => {
            if (HavingAnimator)
            {
                if (animation_type == AnimationType.Bool)
                {
                    anim.SetBool(MoveAnimationName, false);
                }
                else
                {
                    anim.SetInteger(AnimationMoveKey, AnimationMoveStopInt);
                }
            }

            this.gameObject.transform.DOKill();
            StartCoroutine(EndEventInvoke());
            
            tweener.Kill();
        });
    }

    IEnumerator EndEventInvoke(){
        Debug.Log("EndEventInvokeCharactorAutoMove");
        yield return new WaitForSeconds(MoveCompleteToStopDuration);
        auto_move_end_event.Invoke();
    }
    
}
