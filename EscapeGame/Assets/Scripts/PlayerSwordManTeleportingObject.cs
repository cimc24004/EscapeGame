using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
public class PlayerSwordManTeleportingObject : SerializedMonoBehaviour
{
    SpriteRenderer sprite_renderer;
    Animator animator;

    public float AnimationTimeNow;
    public float Direction;
    public float speed;

    public float FadeSpeed;

    Rigidbody2D rigid;
    public AnimatorStateInfo info;
    // public bool openAnimationKey;
    // Start is called before the first frame update
    void Start()
    {
        GameObject Player = GameObject.FindWithTag("Player");
        SpriteRenderer player_render = Player.GetComponent<SpriteRenderer>();
        Debug.Log("SPRITE: " + player_render.sprite);
        this.gameObject.GetComponent<SpriteRenderer>().sprite = player_render.sprite;
        
        animator = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
      
        sprite_renderer.DOFade(0, FadeSpeed).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
            sprite_renderer.DOKill();
            Destroy(this.gameObject);
        });
        // animator.Play(info.shortNameHash, 0, AnimationTimeNow);
        // animator.enabled = false;
        this.transform.localScale = new Vector2(Direction, this.transform.localScale.y);
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void RollReset(){
        
    }

    public void Attack1PlayStart(){

    }

    public void Attack2PlayStart(){

    }

    public void Attack3PlayStart(){

    }

    public void AttacksEnd(){
        
    }

    public void AttacksPlayStart(){

    }

    public void AttacksMiddle(){

    }

}
