using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowScript : MonoBehaviour
{
    private Rigidbody2D rigid;

    private bool HasHit = false;


    public int DurationThrow;

    // Start is called before the first frame update
    void Start()
    {

        rigid = this.gameObject.GetComponent<Rigidbody2D>();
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
        }
    }

    public void SpeedSetAndGO(float speed){
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        rigid.velocity = new Vector2(speed * DurationThrow, 0);

    }
    void OnCollisionEnter2D(Collision2D collision){
        rigid.velocity = Vector2.zero;
        HasHit = true;
        Destroy(this.gameObject, 1f);
    }


}
