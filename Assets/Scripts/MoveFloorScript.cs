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
        //rigid = GetComponent<Rigidbody2D>();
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

        transform.Translate(new Vector2(x * MoveSpeed * 0.02f,0));
    }
 

}
