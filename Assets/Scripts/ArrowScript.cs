using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowScript : MonoBehaviour
{
    Rigidbody2D rigid;

    bool HasHit = false;

    // public float speed;

    public GameObject MyParent;

    public AttackColliderEvent attack_collider_event;

    Quaternion LastRotation;

    public int DurationThrow;

    // Start is called before the first frame update
    void Start()
    {

        rigid = this.gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    void Movement(){
        Vector2 direction = rigid.velocity;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if(!HasHit){
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward); //Applying the angle
            LastRotation = transform.rotation;
        }


        Debug.Log("Direction? Velocity: " + direction);
    }

    public void SpeedSetAndGO(float speed, float Attack, Vector2 KnockPower){
        attack_collider_event.MyParent = this.MyParent.gameObject;
        Debug.Log("AttackColliderEvent: " + this.MyParent);
        Debug.Log("MyParent: " + attack_collider_event);
        if(attack_collider_event.mine_status == AttackColliderEvent.MineStatus.Enemy){
            attack_collider_event.EnemyObject = MyParent.gameObject;
        }
        attack_collider_event.Attack = Attack;
        attack_collider_event.KnockPower = KnockPower;
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        rigid.velocity = Vector2.right * speed * DurationThrow;
    }
    void OnCollisionEnter2D(Collision2D collision){
        rigid.velocity = Vector2.zero;
        // rigid.isKinematic = true;
        HasHit = true;
        if(attack_collider_event != null){
            Destroy(attack_collider_event.gameObject);
        }
        Destroy(this.gameObject, 1f);
    }


}
