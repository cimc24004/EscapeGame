using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class SlashAttackScript : MonoBehaviour
{
    public enum MoveMode
    {
        Rigid,
        Transform
    }
    public float FadeOutTime;
    public MoveMode move_mode;
    public float speed;

    Rigidbody2D rigid;

    SpriteRenderer sprite_renderer;

    GameObject Player;

    public int Direction;

    Vector2 DefaultLocalScale;
    [Header("このオブジェクトを削除させるか否か")]
    public bool DestroyMode = true;
    // Start is called before the first frame update
    void Start()
    {
        DefaultLocalScale = this.transform.localScale;
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        //Player = GameObject.FindWithTag("Player");
        //if(Player.transform.position.x - this.transform.position.x > 0){
        //    Direction = 1;
        //}else{
        //    Direction = -1;
        //}
        this.transform.localScale = new Vector2(DefaultLocalScale.x * Direction, DefaultLocalScale.y);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(move_mode == MoveMode.Rigid)
        {
            rigid.velocity = new Vector2(Direction * speed, rigid.velocity.y);
        }else if(move_mode == MoveMode.Transform)
        {
            this.transform.Translate(new Vector2(Direction * speed, 0));
        }
        if (sprite_renderer !=  null){
            sprite_renderer.DOFade(0, FadeOutTime).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                //player_move.RollPermit = true;
                sprite_renderer.DOKill();
                if (DestroyMode)
                {
                    Destroy(this.gameObject);
                }
            });
        }
    }

}
