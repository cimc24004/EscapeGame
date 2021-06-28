using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveFloorScript : MonoBehaviour
{
    GameObject Target;
    public Vector2 MaxPosition;
    public Vector2 MinPosition;
    Rigidbody2D rigid;
    float x;
    public float MoveSpeed;
    Vector3 DefaultLocalScale;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

        if (this.transform.position.x >= MaxPosition.x)
        {
            x = -1;
        }
        else if (this.transform.position.x <= MinPosition.x)
        {
            x = 1;
        }
        rigid.velocity = new Vector2(x * MoveSpeed, rigid.velocity.y);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GroundCheck"))
        {
            Target = collision.gameObject.transform.parent.gameObject; //DontDestroyOnLoad‚ðŽæ“¾‚·‚é‚½‚ß
            DefaultLocalScale = collision.gameObject.transform.localScale;
            Target.transform.SetParent(this.transform);
            //Target.transform.position = this.transform.position;
            // Target.transform.localScale = DefaultLocalScale;
        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GroundCheck")){
            Target = collision.gameObject.transform.parent.gameObject;
            //Target.transform.SetParent(null);
            Target.transform.SetParent(null);
        }
    }

}
