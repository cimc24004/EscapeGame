using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireKnight_Move : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed;
    public bool MoveMode;
    public bool MomentMoveMode = true;
    private int DirectionToPlayer;
    private GameObject Player;
    private Animator anim;
    public GroundCheckScript ground_check_script;
    private Vector2 DefaultLocalScale;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        anim = this.gameObject.GetComponent<Animator>();
        DefaultLocalScale = this.transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.transform.position.x - this.transform.position.x > 0)
        {
            DirectionToPlayer = 1;
        }
        else 
        {
            DirectionToPlayer = -1;
        }
        this.transform.localScale = new Vector2(DefaultLocalScale.x * DirectionToPlayer, DefaultLocalScale.y);

        if (MoveMode && MomentMoveMode)
        {
            rigid.velocity = new Vector2(DirectionToPlayer * speed, rigid.velocity.y);
        }else if (!MomentMoveMode)
        {
            rigid.velocity = new Vector2(0 * speed, rigid.velocity.y);
        }
        else if(!MoveMode)
        {
            rigid.velocity = new Vector2(0 * speed, rigid.velocity.y);
        }

        if (Vector2.Distance(this.transform.position, Player.transform.position) <= 2)
        {
            MoveMode = false;
        }
        else
        {
            MoveMode = true;
        }
        anim.SetBool("Run", MoveMode);
        anim.SetBool("Grounded", ground_check_script.Ground);
    }

    
}
