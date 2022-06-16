using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LargeSwordManBossMove : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed;
    public bool Stop;
    private GameObject Player;
    private int Direction;
    private Vector2 DefaultLocalScale;
    private Animator anim;
    private LargeSwordManBossController large_sword_man_boss_controller;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        anim = this.gameObject.GetComponent<Animator>();
        DefaultLocalScale = this.transform.localScale;
        large_sword_man_boss_controller = this.gameObject.GetComponent<LargeSwordManBossController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(this.gameObject.transform.position.x - Player.transform.position.x > 0)
        {
            Direction = -1;
        }
        else
        {
            Direction = 1;
        }
        if (large_sword_man_boss_controller.ToPlayerDistance <= large_sword_man_boss_controller.AttackStartRange)
        {
            Stop = true;
        }
        else
        {
            Stop = false;
        }

        this.transform.localScale = new Vector2(DefaultLocalScale.x * Direction, DefaultLocalScale.y);
        if (!Stop)
        {
            rigid.velocity = new Vector2(Direction * speed, rigid.velocity.y);
            anim.SetBool("Run", true);
        }
        else
        {
            rigid.velocity = Vector2.zero;
            anim.SetBool("Run", false);
        }
    }
}
