using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnScript : MonoBehaviour
{
    public string TargetTag = "Enemy";
    public bool col;
    EnemyMove enemy_move;
    Vector2 position;
    // Start is called before the first frame update
    void Start()
    {
        position = this.gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.position = position;
        if(col){

        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == TargetTag){
            enemy_move = other.gameObject.GetComponent<EnemyMove>();
            col = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == TargetTag){
            col = false;
            enemy_move = null;
        }    
    }
}
