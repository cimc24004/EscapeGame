using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SamuraiMasterMove : MonoBehaviour
{
    public float Speed = 5f;

    public float DefaultSpeed = 0;
    public bool PermitMove = true;
    public float StopDistance;
    private Rigidbody2D rigid;
    private SamuraiMasterController samurai_master_controller;
    private bool StopOnce = false;
    private Vector2 DefaultLocalScale;
    private Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        samurai_master_controller = this.gameObject.GetComponent<SamuraiMasterController>();
        DefaultLocalScale = this.transform.localScale;
        anim = this.gameObject.GetComponent<Animator>();
        DefaultSpeed = this.Speed;
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localScale = new Vector2(DefaultLocalScale.x * samurai_master_controller.ToPlayerDirection, DefaultLocalScale.y);
        if(PermitMove && samurai_master_controller.ToPlayerDistance > StopDistance){
            rigid.velocity = new Vector2(samurai_master_controller.ToPlayerDirection * Speed, rigid.velocity.y);
            anim.SetBool("Run", true);
            StopOnce = false;
        }else{
            if(!StopOnce){
                rigid.velocity = Vector2.zero;
                anim.SetBool("Run", false);
                StopOnce = true;
            }
        }
    }
}
