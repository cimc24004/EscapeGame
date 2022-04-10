using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;

public class EnemyMove : SerializedMonoBehaviour
{
    public bool ChaseToPlayer = true;
    public bool LookAtPlayer = true;
    public bool TurnDirection;
    public float speed = 2;
    public string MoveAnimationName = "Walk";
    public float StopRange = 2;
    public float MoveStartRange = 5;
    public bool Fly = false;
    public bool RandomMoveMode;
    [ShowIf("GroundedAnimationOn")]
    public GroundCheckScript ground_check_script;
    [HideInInspector]
    public float EnemyToPlayerAbs;
    private GameObject Player;
    private Animator anim;
    private Rigidbody2D rigid;
    [HideInInspector]
    public float EnemyToPlayerX;
    public float EnemyToPlayerDistance;
    private float RandomMoveTimeNow;
    private bool MoveGO;
    private bool RandomMoveGO;
    private bool move_go_once;
    private int EnemyToPlayerDirection;
    private int DirectionRandomX = 1;
    private Vector2 MyDefaultLocalScale;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        MyDefaultLocalScale = new Vector2(Mathf.Abs(this.gameObject.transform.localScale.x), this.gameObject.transform.localScale.y);
        this.transform.localScale = MyDefaultLocalScale;
    }

    // Update is called once per frame
    void Update()
    {
        EnemyToPlayerX = this.gameObject.transform.position.x - Player.transform.position.x;
        EnemyToPlayerDistance = Vector2.Distance(this.gameObject.transform.position, Player.transform.position);
        EnemyToPlayerAbs = Mathf.Abs(EnemyToPlayerX);
        if(EnemyToPlayerX > 0){
            EnemyToPlayerDirection = -1;
        }else if(EnemyToPlayerX < 0){
            EnemyToPlayerDirection = 1;
        }

        if(LookAtPlayer){
            if(!TurnDirection){
                this.transform.localScale = new Vector2(MyDefaultLocalScale.x * EnemyToPlayerDirection, MyDefaultLocalScale.y);
            }else{
                this.transform.localScale = new Vector2(MyDefaultLocalScale.x * (EnemyToPlayerDirection * -1), MyDefaultLocalScale.y);
            }
        }
        if(RandomMoveGO){
            this.transform.localScale = new Vector2(DirectionRandomX * MyDefaultLocalScale.x, MyDefaultLocalScale.y);
        }
        if(ChaseToPlayer){
            if(EnemyToPlayerAbs < MoveStartRange){
                RandomMoveGO = false;
                if(EnemyToPlayerAbs < StopRange){
                    MoveGO = false;
                }else if(EnemyToPlayerAbs > StopRange){
                    MoveGO = true;
                }
            }else{
                if(RandomMoveMode){
                    RandomMoveGO = true;
                }
                MoveGO = false;
            }
        }
        if(!RandomMoveGO){
            anim.SetBool(MoveAnimationName, MoveGO);
        }else{
            anim.SetBool(MoveAnimationName, true);
        }
    }

    void FixedUpdate()
    {
        if(MoveGO){
            if(!Fly){
                Debug.Log("-----------------------------------------------------------------------");
                Debug.Log("EnemyToPlayerDirection: " + EnemyToPlayerDirection);
                Debug.Log("speed: " + speed);
                Debug.Log("-----------------------------------------------------------------------");
                rigid.velocity = new Vector2(EnemyToPlayerDirection * speed, rigid.velocity.y);
                    //もしランダムにうごくなら　
            }else if (Fly)
            {
                Vector2 forward = Vector2.Scale((Player.transform.position - this.transform.position), new Vector3(1, 1, 0)).normalized;
                rigid.velocity = forward * speed;
            }     
            move_go_once = false;   
        }else{
            if(!move_go_once){
                rigid.velocity = new Vector2(0, rigid.velocity.y);
                move_go_once = true;
            }
        }
        if(RandomMoveGO){
            RandomMoveTimeNow += Time.deltaTime;
            if(RandomMoveTimeNow > 1){
                float random = Random.Range(-1, 2);
                if(random > 0){
                    DirectionRandomX = 1;
                }else if(random < 0){
                    DirectionRandomX = -1;
                }
                RandomMoveTimeNow = 0;
            }
            rigid.velocity = new Vector2(DirectionRandomX * speed, rigid.velocity.y);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Turn"){
            Debug.Log("Stay----------------------------");
            if(RandomMoveGO){
                DirectionRandomX *= -1;
            }
        }
    }
}
