using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteInEditMode]
public class MoveFloorTest : MonoBehaviour
{
    CircleMove circle_move;
    MoveFloorScript move_floor_script;

    public bool RunOnEdit;
    // Start is called before the first frame update
    void Start()
    {
        circle_move = this.gameObject.GetComponent<CircleMove>();
        move_floor_script = this.gameObject.GetComponent<MoveFloorScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (RunOnEdit)
        {
            if (circle_move != null)
            {
                circle_move.CircleMoveGo();
                circle_move.DefaultPositionSet();
            }
            if (move_floor_script != null)
            {
                move_floor_script.MoveGo();
            }

        }
        else
        {
            if(move_floor_script != null)
            {
                move_floor_script.DefaultPositionSet();
            }else if(circle_move != null)
            {
                circle_move.DefaultPositionSet();
            }
        }

    }
}
