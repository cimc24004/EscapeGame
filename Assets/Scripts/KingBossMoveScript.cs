using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KingBossMoveScript : MonoBehaviour
{
    //Objects
    GameObject GroundCheck;

    //Component
    Rigidbody2D rigid;
    Animator animator;

    //Class
    GroundCheckScript ground_check_script;

    //variable
    public bool MoveMode;
    
    Vector2 MyLocalScale;
    GameObject Player;

    float X;

    public float speed;
    // Start is called before the first frame update
    void Start()
    {
        GroundCheck = this.gameObject.transform.Find("GroundCheck").gameObject;
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        animator = this.gameObject.GetComponent<Animator>();
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        Player = GameObject.FindWithTag("Player");

        MyLocalScale = new Vector2(Mathf.Abs(this.transform.localScale.x), Mathf.Abs(this.transform.localScale.y));
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        if(Player.transform.position.x - this.transform.position.x > 0.1f){
            X = 1;
        }else if(Player.transform.position.x - this.transform.position.x < -0.1f){
            X = -1;
        }
        this.transform.localScale = new Vector2(X * MyLocalScale.x, MyLocalScale.y);
        if(MoveMode){
            rigid.velocity = new Vector2(X * speed, rigid.velocity.y);
        }else{
            X = 0;
            rigid.velocity = new Vector2(0, 0);
        }
        animator.SetBool("Run", MoveMode);
        animator.SetBool("Ground", ground_check_script.Ground);
    }
}
