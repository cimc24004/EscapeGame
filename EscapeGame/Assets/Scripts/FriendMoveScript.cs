using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendMoveScript : MonoBehaviour
{
    public GameObject ChaseToObject;
    public bool MoveMode;
    public bool Walk;

    Rigidbody2D rigid;

    Animator anim;

    public float speed;

    float VectorX;
    float y;


    public float StopDistance;

    Vector2 DefaultLocalScale;

    float DistanceToObject;

    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        DefaultLocalScale = this.transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        DistanceToObject = this.transform.position.x - ChaseToObject.transform.position.x;
        if(DistanceToObject > 0){
            VectorX = -1;
        }else if(DistanceToObject < 0){
            VectorX = 1;
        }
        this.transform.localScale = new Vector2(DefaultLocalScale.x * VectorX, DefaultLocalScale.y);
        if(MoveMode && StopDistance <= Mathf.Abs(DistanceToObject)){
            rigid.velocity = new Vector2(speed * VectorX, rigid.velocity.y); 
            Walk = true;
        }else{
            Walk = false;
        }

        anim.SetBool("Walk", Walk);
    }
}
