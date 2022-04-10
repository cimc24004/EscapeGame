using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheckSend : MonoBehaviour
{
    public ColliderSmallCheck[] colliders_small_check;
    public GroundCheckScript ground_check_script;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(colliders_small_check[0].Ground || colliders_small_check[1].Ground || 
           colliders_small_check[2].Ground){
                ground_check_script.GroundModeSet(true);
        }else if(!colliders_small_check[0].Ground && !colliders_small_check[1].Ground && 
           !colliders_small_check[2].Ground){
            ground_check_script.GroundModeSet(false);
        }
        if(colliders_small_check[0].MoveFloor || colliders_small_check[1].MoveFloor ||
           colliders_small_check[2].MoveFloor){
               ground_check_script.MoveFloorMode = true;

               if(colliders_small_check[0].MoveFloorObject != null){
                   ground_check_script.MoveFloor = colliders_small_check[0].MoveFloorObject;
               }else if(colliders_small_check[1].MoveFloorObject != null){
                   ground_check_script.MoveFloor = colliders_small_check[1].MoveFloorObject;
               }else if(colliders_small_check[2].MoveFloorObject != null){
                   ground_check_script.MoveFloor = colliders_small_check[2].MoveFloorObject;
               }
               
        }else if(!colliders_small_check[0].MoveFloor && !colliders_small_check[1].MoveFloor
                    && !colliders_small_check[2].MoveFloor){
                ground_check_script.MoveFloorMode = false;
        }
    }
}
