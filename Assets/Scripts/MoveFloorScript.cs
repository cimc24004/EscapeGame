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
    bool once = false;
    Vector3 defaultScale;
    Vector3 lossScale;
    Vector3 localScale;
    VectorFloatScript vector_float;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        vector_float = GetComponent<VectorFloatScript>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (this.transform.position.x >= MaxPosition.x)
        {
            x = -1;
        }
        else if (this.transform.position.x <= MinPosition.x)
        {
            x = 1;
        }

        transform.Translate(new Vector2(x * MoveSpeed * 0.02f, rigid.velocity.y));
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.CompareTag("GroundCheck"))
        {
            Debug.Log("Ground Touch!");
            Target = collision.gameObject.transform.gameObject; //DontDestroyOnLoad‚ðŽæ“¾‚·‚é‚½‚ß
            //collision.gameObject.GetComponent<PlayerMoveScript>().VectorX = collision.gameObject.transform.localScale.x;
            //defaultScale = Target.transform.lossyScale;
            //Target.transform.localScale = new Vector3(,, 1);
            Target = collision.gameObject.transform.gameObject; //DontDestroyOnLoad‚ðŽæ“¾‚·‚é‚½‚ß
            Target.transform.SetParent(this.transform, true);
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GroundCheck"))
        {
            Debug.Log("Ground Touch!");

        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GroundCheck")){
            Target = collision.gameObject.transform.gameObject;
            //Target.transform.SetParent(null);
            Target.transform.SetParent(GameObject.FindWithTag("DontDestroyOnLoad").transform);
            once = false;
        }
    }

}
