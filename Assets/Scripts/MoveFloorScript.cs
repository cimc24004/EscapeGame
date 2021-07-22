using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MoveFloorScript : MonoBehaviour
{

    GameObject Target;
    public Vector2 Range;
    Vector2 RangeMove;
    Rigidbody2D rigid;
    public float x;
    public float y;
    Vector2 DefaultPosition;
    public float MoveSpeed;
    bool once = false;
    VectorFloatScript vector_float;

    MoveFloorTest move_floor_test;
    // Start is called before the first frame update
    void Start()
    {
        //rigid = GetComponent<Rigidbody2D>();
        vector_float = GetComponent<VectorFloatScript>();
        DefaultPosition = this.transform.position;
        RangeMove = new Vector2(Range.x + DefaultPosition.x, Range.y + DefaultPosition.y);
        move_floor_test = this.gameObject.GetComponent<MoveFloorTest>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
       
       MoveGo();
    }

    public void MoveGo()
    {
        if (Range.x != 0)
        {
            if (DefaultPosition.x >= this.transform.position.x)
            {
                x = 1;
            }
            else if (RangeMove.x <= this.transform.position.x)
            {
                x = -1;
            }
        }

        if (Range.y != 0)
        {
            if (DefaultPosition.y >= this.transform.position.y)
            {
                y = 1;
            }
            else if (RangeMove.y <= this.transform.position.y)
            {
                y = -1;
            }
        }
       // transform.Translate(new Vector2(x * MoveSpeed * 0.01f, y * MoveSpeed * 0.01f));
        transform.position += new Vector3(x * MoveSpeed * 0.01f, y * MoveSpeed * 0.01f, 0);
    }

    public void DefaultPositionSet()
    {
        transform.position = DefaultPosition;
    }
}
