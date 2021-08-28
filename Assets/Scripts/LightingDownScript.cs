using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightingDownScript : MonoBehaviour
{
    public float Power;
    Animator anim;

    public float Attack;
    public Vector2 KnockPower;

    BoxCollider2D collider;

    // Start is called before the first frame update
    void Start()
    {
        collider = this.gameObject.GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AnimEnd(){
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        Debug.Log("CollisionTargetObject: " + collision.gameObject.tag);
        PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
        PlayerStatusGunMan player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
        if(collision.gameObject.tag == "Player"){
            if(player_status != null){
                player_status.Attacked(Attack, KnockPower);
            }else if(player_status_gun_man != null){
                player_status_gun_man.Attacked(Attack, KnockPower);
            }
        }
    }
}
