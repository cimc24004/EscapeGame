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
    public EnemyStatus my_parent_enemy;
    Quaternion LastRotation;

    public int DurationThrow;

    // Start is called before the first frame update
    void Start()
    {

        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Debug.Log("Start_arrowPosition: " + this.transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        if(my_parent_enemy != null){
            if(my_parent_enemy.ParriedEventStart){
                //親がパリィされてたら
                Destroy(this.gameObject);
            }
        }

    }

    void FixedUpdate()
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
    }

    public void SpeedSetAndGO(float speed, float Attack, Vector2 KnockPower){
        attack_collider_event.MyParent = this.MyParent.gameObject;
        if(attack_collider_event.mine_status == AttackColliderEvent.MineStatus.Enemy){
            attack_collider_event.EnemyObject = MyParent.gameObject;
        }
        attack_collider_event.Attack = Attack;
        attack_collider_event.KnockPower = KnockPower;
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        my_parent_enemy = MyParent.GetComponent<EnemyStatus>();
        
        rigid.velocity = new Vector2(speed * DurationThrow, 0);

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
