using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderSmallCheck : MonoBehaviour
{
    public string GroundName = "Ground";

    public bool Ground;
    public bool MoveFloor;
    RaycastHit2D hitObject_ground;
    RaycastHit2D hitObject_move_floor;
    public LayerMask GroundLayerMask;
    public LayerMask MoveFloorLayerMask;
    public GameObject Target;
    public GameObject MoveFloorObject;
    void Update()
    {
        hitObject_ground = Physics2D.Linecast(Target.transform.position,this.gameObject.transform.position,GroundLayerMask);
        hitObject_move_floor = Physics2D.Linecast(Target.transform.position, this.gameObject.transform.position, MoveFloorLayerMask);
        if(hitObject_ground.collider){
            Ground = true;
        }else{
            Ground = false;
        }
        if(hitObject_move_floor.collider){
            MoveFloorObject = hitObject_move_floor.collider.gameObject;
            MoveFloor = true;
        }else{
            MoveFloorObject = null;
            MoveFloor = false;
        }
        
    }
    // void OnTriggerStay2D(Collider2D other)
    // {
    //     if(other.gameObject.tag == GroundName){
    //         Ground = true;
    //     }
    // }
    // void OnTriggerExit2D(Collider2D other)
    // {
    //     if(other.gameObject.tag == GroundName){
    //         Ground = false;
    //     }
    // }
}
