using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlopeScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.gameObject.tag == "Enemy"){
            ChaseToPlayer chase_to_player = collision.gameObject.GetComponent<ChaseToPlayer>();
            chase_to_player.speed += 1;
        }
        if(collision.gameObject.tag == "Boss"){

        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if(collision.gameObject.tag == "Enemy"){
            ChaseToPlayer chase_to_player = collision.gameObject.GetComponent<ChaseToPlayer>();
            chase_to_player.speed = chase_to_player.InitSpeed;
        }
        
    }
}
