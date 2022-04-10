using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlopeScript : MonoBehaviour
{
    Rigidbody2D enemy_rigid;
    bool collisionMode;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(collisionMode && enemy_rigid != null){
            enemy_rigid.AddForce(Vector2.up * 2);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.gameObject.tag == "Enemy"){
            enemy_rigid = collision.gameObject.GetComponent<Rigidbody2D>();
            Debug.Log(enemy_rigid);
            collisionMode = true;
        }
        if(collision.gameObject.tag == "Boss"){

        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if(collision.gameObject.tag == "Enemy"){
            enemy_rigid = null;
            collisionMode = false;
        }
        
    }
}
