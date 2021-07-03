using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootObjectScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("CollisionObject: " + collision.gameObject.name);
        if(collision.gameObject.tag == "FloatFloor")
        {
            GroundCheckScript ground_check = GameObject.FindWithTag("Player").GetComponent<PlayerMoveScript>().GroudCheck.GetComponent<GroundCheckScript>();
            ground_check.FloatFloorMode = false;
            ground_check.MoveFloorMode = false;
            ground_check.usually_ground = false;
            ground_check.Ground = false;
        }
    }
}
