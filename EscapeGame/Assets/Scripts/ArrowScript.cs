using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowScript : MonoBehaviour
{
    Rigidbody2D rigid;

    bool HasHit = false;

    // public float speed;

    public GameObject MyParent;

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
        
        rigid.velocity = new Vector2(speed * DurationThrow, 0);

    }
    void OnCollisionEnter2D(Collision2D collision){
        rigid.velocity = Vector2.zero;
        // rigid.isKinematic = true;
        HasHit = true;
        Destroy(this.gameObject, 1f);
    }


}
